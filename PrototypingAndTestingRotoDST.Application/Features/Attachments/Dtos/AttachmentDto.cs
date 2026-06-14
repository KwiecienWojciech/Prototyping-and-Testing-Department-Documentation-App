public class AttachmentDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = null!;
    public string BlobUri { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public string UploadedBy { get; set; } = null!;
}
