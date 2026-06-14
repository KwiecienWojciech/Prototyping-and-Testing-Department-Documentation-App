public class PrototypeGeneralObservationAttachmentDto
{
    public int Id { get; set; }

    // Powiązanie z encją nadrzędną (GeneralObservation)
    public int PrototypeGeneralObservationId { get; set; } // ✅ POPRAWIONE

    // Dane pliku
    public string FileName { get; set; } = null!;
    public string BlobUri { get; set; } = null!;
    public string Description { get; set; } = string.Empty;

    // Metadane
    public DateTime UploadedAt { get; set; }
    public string UploadedBy { get; set; } = null!;
}
