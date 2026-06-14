namespace PrototypingAndTestingRotoDST.Application.Attachments.DTOs
{
    public class DeleteAttachmentDto
    {
        public int AttachmentId { get; set; }
        public int TestOrderId { get; set; } // niepotrzebny do usunięcia, ale wysyłany z frontu
    }
}
