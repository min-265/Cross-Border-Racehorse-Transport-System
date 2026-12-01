namespace HorseTransport.DataAccess.Entities;

public class TransportDocument
{
    public int DocumentId { get; set; }
    public int? ShipmentId { get; set; }
    public int HorseId { get; set; }
    public int? RegulationId { get; set; }
    public int UploadedBy { get; set; }
    public string DocType { get; set; } = string.Empty;
    public string? DocNumber { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Status { get; set; } = "submitted"; // draft, submitted, approved, rejected, expired
    public string? ReviewerNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual Shipment? Shipment { get; set; }
    public virtual Horse Horse { get; set; } = null!;
    public virtual Regulation? Regulation { get; set; }
    public virtual User Uploader { get; set; } = null!;
    public virtual ICollection<DocumentApproval> DocumentApprovals { get; set; } = new List<DocumentApproval>();
}
