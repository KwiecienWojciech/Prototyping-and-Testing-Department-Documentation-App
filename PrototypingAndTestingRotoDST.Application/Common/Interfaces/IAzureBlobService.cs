using System.IO;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IAzureBlobService
    {
        /// <summary>
        /// Uploads a blob into the container.
        /// </summary>
        /// <param name="stream">Input stream with file content.</param>
        /// <param name="fileName">Original file name (used for blob name and content type resolution).</param>
        /// <param name="folder">Target folder inside container.</param>
        /// <param name="contentType">MIME type (default: application/octet-stream).</param>
        /// <param name="description">Optional description metadata.</param>
        /// <param name="customContainer">Optional container override (otherwise default from config).</param>
        Task<string> UploadAsync(
            Stream stream,
            string fileName,
            string folder,
            string contentType = "application/octet-stream",
            string? description = null,
            string? customContainer = null);

        /// <summary>
        /// Deletes a blob by its full URI.
        /// </summary>
        /// <param name="blobUri">Full blob URI (including container and path).</param>
        /// <param name="customContainer">Optional container override.</param>
        Task DeleteAsync(string blobUri, string? customContainer = null);

        /// <summary>
        /// Opens a read stream for the blob (with ContentType).
        /// </summary>
        /// <param name="blobUri">Full blob URI.</param>
        /// <param name="customContainer">Optional container override.</param>
        Task<(Stream Stream, string ContentType)> OpenReadAsync(
            string blobUri,
            string? customContainer = null);
    }
}
