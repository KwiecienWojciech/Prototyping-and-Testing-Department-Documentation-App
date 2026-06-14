using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Infrastructure.Storage
{
    public class AzureBlobService : IAzureBlobService
    {
        private readonly IConfiguration _configuration;

        // Sensible defaults for large uploads; tune per environment
        private const int DefaultBlockSizeMb = 8;   // 8 MB blocks work well almost everywhere
        private const int DefaultConcurrency = 4;   // 4 parallel blocks; raise to 8–16 on strong machines

        public AzureBlobService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ============================================================
        // Overload required by IAzureBlobService (matches interface)
        // ============================================================
        public Task<string> UploadAsync(
            Stream stream,
            string fileName,
            string folder,
            string contentType = "application/octet-stream",
            string? description = null,
            string? customContainer = null)
        {
            // Delegate to the extended method with default values
            return UploadAsync(
                stream,
                fileName,
                folder,
                contentType,
                description,
                customContainer,
                progress: null,
                cancellationToken: default);
        }

        /// <summary>
        /// Uploads a blob using block upload (chunked) with proper Content-Type and optional metadata.
        /// Returns the blob URI (note: if the container is private, you need SAS or proxy to access).
        /// </summary>
        /// <param name="stream">Input stream (will be read sequentially).</param>
        /// <param name="fileName">Original file name (used to infer ContentType and saved in path).</param>
        /// <param name="folder">Folder inside container (e.g. "attachments/validationorders/123/report").</param>
        /// <param name="contentType">Optional explicit content type; inferred from extension if octet-stream.</param>
        /// <param name="description">Optional "description" metadata.</param>
        /// <param name="customContainer">Optional container override; otherwise from config "AzureStorage:ContainerName".</param>
        /// <param name="progress">Optional progress callback (bytes uploaded so far).</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public async Task<string> UploadAsync(
            Stream stream,
            string fileName,
            string folder,
            string contentType = "application/octet-stream",
            string? description = null,
            string? customContainer = null,
            IProgress<long>? progress = null,
            CancellationToken cancellationToken = default)
        {
            // --- Resolve config ---
            var containerName = customContainer ?? _configuration["AzureStorage:ContainerName"];
            var connectionString = _configuration["AzureStorage:ConnectionString"];

            if (string.IsNullOrWhiteSpace(containerName))
                throw new ArgumentNullException(nameof(containerName), "Blob container name cannot be null or empty.");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "Azure Storage connection string is not configured.");

            // --- Ensure container exists (no public access by default) ---
            var containerClient = new BlobContainerClient(connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken)
                                 .ConfigureAwait(false);

            // --- Build target path ---
            var safeFileName = SanitizeFileName(fileName);
            var blobName = $"{TrimSlashes(folder)}/{Guid.NewGuid()}_{safeFileName}".Trim('/');
            var blobClient = containerClient.GetBlobClient(blobName);

            // --- Resolve content-type ---
            var resolvedContentType = ResolveContentType(safeFileName, contentType);

            // --- Headers & metadata ---
            var headers = new BlobHttpHeaders
            {
                ContentType = resolvedContentType
                // If you ever want to force download:
                // ContentDisposition = $"attachment; filename=\"{EscapeForContentDisposition(safeFileName)}\""
            };

            var metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(description))
                metadata["description"] = description;

            // --- Storage transfer options (chunked upload) ---
            var blockSize = Math.Max(1, DefaultBlockSizeMb) * 1024 * 1024; // bytes
            var transferOptions = new Azure.Storage.StorageTransferOptions
            {
                InitialTransferSize = blockSize,     // first block
                MaximumTransferSize = blockSize,     // subsequent blocks
                MaximumConcurrency = Math.Max(1, DefaultConcurrency)
            };

            // --- Attempt to reset stream position if possible ---
            if (stream.CanSeek)
            {
                try { stream.Position = 0; } catch { /* ignore */ }
            }

            // --- Compose upload options with optional progress handler ---
            var uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = headers,
                Metadata = metadata,
                TransferOptions = transferOptions
            };

            if (progress != null)
            {
                uploadOptions.ProgressHandler = new Progress<long>(bytes =>
                {
                    // Azure SDK reports total uploaded bytes for this request
                    progress.Report(bytes);
                });
            }

            try
            {
                await blobClient.UploadAsync(stream, uploadOptions, cancellationToken).ConfigureAwait(false);
                return blobClient.Uri.ToString();
            }
            catch (RequestFailedException ex) when (ex.Status == 413)
            {
                // 413 Payload Too Large: hosting/proxy limit (IIS/nginx/AppGW/FrontDoor)
                throw new InvalidOperationException(
                    "Upload rejected by the hosting layer (HTTP 413 - Payload Too Large). " +
                    "Increase request body limits on proxy/IIS/nginx/App Service or use direct-to-blob SAS upload.",
                    ex);
            }
            catch (RequestFailedException ex) when (ex.Status == 408 || ex.Status == 504)
            {
                // Timeout from network/proxy
                throw new TimeoutException(
                    "Upload timed out (HTTP timeout from proxy/server). Increase timeouts or reduce block size/concurrency.",
                    ex);
            }
        }

        /// <summary>
        /// Deletes a blob by full blob URI. Container can be overridden if needed.
        /// </summary>
        public async Task DeleteAsync(string blobUri, string? customContainer = null)
        {
            var containerName = customContainer ?? _configuration["AzureStorage:ContainerName"];
            if (string.IsNullOrWhiteSpace(containerName))
                throw new ArgumentNullException(nameof(containerName), "Blob container name cannot be null or empty.");

            var connectionString = _configuration["AzureStorage:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "Azure Storage connection string is not configured.");

            var containerClient = new BlobContainerClient(connectionString, containerName);

            // Derive blob name from full URI
            var containerUri = containerClient.Uri.ToString().TrimEnd('/');
            var normalizedUri = blobUri.Trim();
            if (!normalizedUri.StartsWith(containerUri, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The provided blobUri does not belong to the configured container.", nameof(blobUri));

            var blobName = Uri.UnescapeDataString(normalizedUri.Substring(containerUri.Length).TrimStart('/'));
            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync().ConfigureAwait(false);
        }

        /// <summary>
        /// Opens a readable stream for the blob (prefers direct SAS if present in the Uri).
        /// Returns (Stream, ContentType).
        /// </summary>
        public async Task<(Stream Stream, string ContentType)> OpenReadAsync(string blobUri, string? customContainer = null)
        {
            if (string.IsNullOrWhiteSpace(blobUri))
                throw new ArgumentNullException(nameof(blobUri));

            var uri = new Uri(blobUri, UriKind.Absolute);

            // 1) If SAS present – read directly via URL (works even if stored under a different account/container)
            if (!string.IsNullOrEmpty(uri.Query) && uri.Query.Contains("sig=", StringComparison.OrdinalIgnoreCase))
            {
                var directClient = new BlobClient(uri);
                var directResult = await directClient.DownloadStreamingAsync().ConfigureAwait(false);
                var directContentType = directResult.Value.Details.ContentType ?? "application/octet-stream";
                return (directResult.Value.Content, directContentType);
            }

            // 2) No SAS – parse account/container/blob from the Uri and read using configured connection string
            if (uri.Segments.Length < 3)
                throw new ArgumentException("Blob URI seems incomplete (cannot parse container and blob name).", nameof(blobUri));

            var containerFromUri = uri.Segments[1].TrimEnd('/');
            var blobName = string.Concat(uri.Segments.Skip(2)); // keeps slashes and encoded characters

            var resolvedContainer = !string.IsNullOrWhiteSpace(customContainer) ? customContainer : containerFromUri;

            var connectionString = _configuration["AzureStorage:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "Azure Storage connection string is not configured.");

            var containerClient = new BlobContainerClient(connectionString, resolvedContainer);
            var blobClient = containerClient.GetBlobClient(Uri.UnescapeDataString(blobName));

            var result = await blobClient.DownloadStreamingAsync().ConfigureAwait(false);
            var contentType = result.Value.Details.ContentType ?? "application/octet-stream";
            return (result.Value.Content, contentType);
        }

        // ================= Helpers =================

        private static string ResolveContentType(string fileName, string? provided)
        {
            // If caller already provided an explicit type, keep it.
            if (!string.IsNullOrWhiteSpace(provided) &&
                !string.Equals(provided, "application/octet-stream", StringComparison.OrdinalIgnoreCase))
                return provided;

            var ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".xls" => "application/vnd.ms-excel",
                ".xlsm" => "application/vnd.ms-excel.sheet.macroEnabled.12",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".doc" => "application/msword",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".ppt" => "application/vnd.ms-powerpoint",

                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",

                ".mp4" => "video/mp4",
                ".webm" => "video/webm",
                ".mov" => "video/quicktime",
                ".mkv" => "video/x-matroska",
                ".avi" => "video/x-msvideo",

                ".txt" => "text/plain",
                ".csv" => "text/csv",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".zip" => "application/zip",
                _ => "application/octet-stream"
            };
        }

        private static string SanitizeFileName(string fileName)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(fileName.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
            return string.IsNullOrWhiteSpace(cleaned) ? "file" : cleaned;
        }

        private static string TrimSlashes(string? folder)
        {
            if (string.IsNullOrWhiteSpace(folder)) return string.Empty;
            return folder.Replace('\\', '/').Trim('/');
        }

        private static string EscapeForContentDisposition(string fileName)
        {
            // RFC6266 safe escaping for simple cases
            return fileName.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
