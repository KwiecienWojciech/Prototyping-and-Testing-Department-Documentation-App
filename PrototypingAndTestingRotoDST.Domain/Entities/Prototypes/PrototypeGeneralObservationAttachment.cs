using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

public class PrototypeGeneralObservationAttachment
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public string FileName { get; set; } = null!;
    public string BlobUri { get; set; } = null!;
    public DateTime UploadedAt { get; set; }
    public string UploadedBy { get; set; } = null!;

    public int PrototypeGeneralObservationId { get; set; } // ZMIANA
    public PrototypeGeneralObservation PrototypeGeneralObservation { get; set; } = null!;
}
