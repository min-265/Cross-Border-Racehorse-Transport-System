namespace HorseTransport.DataAccess.Entities;

public class DocumentApproval
{
    public int ApprovalId { get; set; }
    public int DocumentId { get; set; }
    public int? ApprovedBy { get; set; }
    public string AuthorityName { get; set; } = string.Empty;
    public string Status { get; set; } = "pending"; // pending, approved, rejected
    public DateTime? ApprovalDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual TransportDocument Document { get; set; } = null!;
    public virtual User? Approver { get; set; }
}
