using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

// ImageSharp (miniatury) – UWAGA: NIE używaj System.Drawing.*
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class PrototypePhotoService : IPrototypePhotoService
    {
        private readonly IApplicationDbContext _db;
        private readonly IAzureBlobService _blob;
        private readonly IConfiguration _cfg;
        private readonly ILogger<PrototypePhotoService> _logger;

        // docelowy wymiar miniatury (dłuższy bok)
        private const int ThumbMaxSize = 480;
        private const int ThumbJpegQuality = 70;

        public PrototypePhotoService(
            IApplicationDbContext db,
            IAzureBlobService blob,
            IConfiguration cfg,
            ILogger<PrototypePhotoService> logger)
        {
            _db = db;
            _blob = blob;
            _cfg = cfg;
            _logger = logger;
        }

        /// <summary>
        /// Uploaduje pliki (image/video) do Azure Blob, dla zdjęć generuje miniaturę i zapisuje metadane w DB.
        /// Zwraca listę DTO z Uri oryginału i miniatury (jeśli dotyczy).
        /// </summary>
        public async Task<IReadOnlyList<PrototypePhotoDto>> UploadAsync(
            int prototypeOrderId,
            IEnumerable<IFormFile> files,
            CancellationToken ct)
        {
            if (prototypeOrderId <= 0)
                throw new ArgumentOutOfRangeException(nameof(prototypeOrderId), "prototypeOrderId must be > 0.");

            var container = _cfg["AzureStorage:PrototypingPhotosContainerName"]
                ?? throw new InvalidOperationException("Missing AzureStorage:PrototypingPhotosContainerName.");

            var folder = $"prototypes/{prototypeOrderId}";
            var created = new List<PrototypePhoto>();

            static bool IsAllowed(string? mime) =>
                !string.IsNullOrWhiteSpace(mime) &&
                (mime.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ||
                 mime.StartsWith("video/", StringComparison.OrdinalIgnoreCase));

            var list = files?.Where(f => f != null && f.Length > 0).ToList() ?? new List<IFormFile>();
            _logger.LogInformation("Upload start: PrototypeOrderId={Id}, Files={Count}", prototypeOrderId, list.Count);

            foreach (var f in list)
            {
                try
                {
                    if (!IsAllowed(f.ContentType))
                    {
                        _logger.LogWarning("Skipped (content-type not allowed): {Name}, CT={CT}, Size={Size}",
                            f.FileName, f.ContentType, f.Length);
                        continue;
                    }

                    _logger.LogInformation("Uploading: {Name}, CT={CT}, Size={Size}",
                        f.FileName, f.ContentType, f.Length);

                    // 1) Upload oryginału
                    await using var stream = f.OpenReadStream(); // limity masz w Program.cs/kontrolerze
                    var blobUri = await _blob.UploadAsync(
                        stream: stream,
                        fileName: f.FileName,
                        folder: folder,
                        contentType: f.ContentType ?? "application/octet-stream",
                        description: null,
                        customContainer: container);

                    string? thumbUri = null;

                    // 2) Miniatura dla zdjęć
                    if ((f.ContentType ?? "").StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            await using var inStream = f.OpenReadStream(); // osobny odczyt do miniatury

                            // >>> POPRAWKA: używamy overloadu Image.LoadAsync(Stream, CancellationToken)
                            using var image = await Image.LoadAsync(inStream, ct);

                            image.Mutate(x => x.Resize(new ResizeOptions
                            {
                                Mode = ResizeMode.Max,
                                Size = new Size(ThumbMaxSize, ThumbMaxSize)
                            }));

                            await using var thumbMs = new MemoryStream();
                            await image.SaveAsJpegAsync(
                                thumbMs,
                                new JpegEncoder { Quality = ThumbJpegQuality },
                                ct);

                            thumbMs.Position = 0;

                            var thumbName = Path.GetFileNameWithoutExtension(f.FileName) + "_thumb.jpg";
                            thumbUri = await _blob.UploadAsync(
                                stream: thumbMs,
                                fileName: thumbName,
                                folder: folder,
                                contentType: "image/jpeg",
                                description: "thumbnail",
                                customContainer: container);

                            _logger.LogInformation("Thumbnail generated: {Name} -> {ThumbUri}", f.FileName, thumbUri);
                        }
                        catch (OperationCanceledException)
                        {
                            _logger.LogWarning("Thumbnail generation cancelled for {Name}", f.FileName);
                            throw;
                        }
                        catch (Exception tex)
                        {
                            // Nie blokuj całego uploadu jeśli thumbnail nie wyjdzie
                            _logger.LogWarning(tex, "Thumbnail generation failed for {Name}", f.FileName);
                        }
                    }

                    var entity = new PrototypePhoto
                    {
                        PrototypeOrderId = prototypeOrderId,
                        FileName = f.FileName,
                        BlobUri = blobUri,
                        ThumbnailUri = thumbUri, // zapisujemy miniaturę jeśli powstała
                        ContentType = f.ContentType ?? "application/octet-stream",
                        SizeBytes = f.Length,
                        UploadedAtUtc = DateTime.UtcNow
                    };

                    _db.PrototypePhotos.Add(entity);
                    created.Add(entity);

                    _logger.LogInformation("Uploaded OK: {Name} -> {BlobUri}", f.FileName, blobUri);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning("Upload cancelled: {Name}", f.FileName);
                    throw; // przerywamy, aby caller dostał informację o anulowaniu
                }
                catch (Exception ex)
                {
                    // Logujemy błąd konkretnego pliku i lecimy dalej z następnymi
                    _logger.LogError(ex, "Upload failed for file {Name} (CT={CT}, Size={Size})",
                        f.FileName, f.ContentType, f.Length);
                }
            }

            if (created.Count > 0)
            {
                await _db.SaveChangesAsync(ct);
                _logger.LogInformation("DB SaveChanges OK. Inserted={Count}", created.Count);
            }
            else
            {
                _logger.LogWarning("No files created (all skipped or failed).");
            }

            return created.Select(e => new PrototypePhotoDto
            {
                Id = e.Id,
                PrototypeOrderId = e.PrototypeOrderId,
                FileName = e.FileName,
                BlobUri = e.BlobUri,
                ThumbnailUri = e.ThumbnailUri, // zwracamy miniaturę
                ContentType = e.ContentType,
                SizeBytes = e.SizeBytes,
                UploadedAtUtc = e.UploadedAtUtc.ToString("o")
            }).ToList();
        }

        /// <summary>
        /// Lista załączników dla danego PrototypeOrder (z miniaturami).
        /// </summary>
        public async Task<IReadOnlyList<PrototypePhotoDto>> ListAsync(int prototypeOrderId, CancellationToken ct)
        {
            var items = await _db.PrototypePhotos
                .Where(p => p.PrototypeOrderId == prototypeOrderId)
                .OrderByDescending(p => p.UploadedAtUtc)
                .ToListAsync(ct);

            return items.Select(e => new PrototypePhotoDto
            {
                Id = e.Id,
                PrototypeOrderId = e.PrototypeOrderId,
                FileName = e.FileName,
                BlobUri = e.BlobUri,
                ThumbnailUri = e.ThumbnailUri,
                ContentType = e.ContentType,
                SizeBytes = e.SizeBytes,
                UploadedAtUtc = e.UploadedAtUtc.ToString("o")
            }).ToList();
        }

        /// <summary>
        /// Usuwa blob(y) i metadane.
        /// </summary>
        public async Task DeleteAsync(int photoId, CancellationToken ct)
        {
            var entity = await _db.PrototypePhotos.FirstOrDefaultAsync(p => p.Id == photoId, ct);
            if (entity == null)
            {
                _logger.LogWarning("Delete skipped: photo {PhotoId} not found", photoId);
                return;
            }

            var container = _cfg["AzureStorage:PrototypingPhotosContainerName"]
                ?? throw new InvalidOperationException("Missing AzureStorage:PrototypingPhotosContainerName.");

            try
            {
                await _blob.DeleteAsync(entity.BlobUri, customContainer: container);
                _logger.LogInformation("Blob deleted for photo {PhotoId}", photoId);
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 404)
            {
                _logger.LogWarning("Blob already missing for photo {PhotoId} (404). Treating as success.", photoId);
            }

            if (!string.IsNullOrWhiteSpace(entity.ThumbnailUri))
            {
                try
                {
                    await _blob.DeleteAsync(entity.ThumbnailUri, customContainer: container);
                    _logger.LogInformation("Thumbnail blob deleted for photo {PhotoId}", photoId);
                }
                catch (Azure.RequestFailedException ex) when (ex.Status == 404)
                {
                    _logger.LogWarning("Thumbnail blob already missing for photo {PhotoId} (404).", photoId);
                }
            }

            _db.PrototypePhotos.Remove(entity);
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Photo {PhotoId} metadata removed from DB", photoId);
        }
    }
}
