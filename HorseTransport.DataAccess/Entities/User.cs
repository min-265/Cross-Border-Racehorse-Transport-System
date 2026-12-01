namespace HorseTransport.DataAccess.Entities;

public class User
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public virtual Role Role { get; set; } = null!;
    public virtual ICollection<Horse> Horses { get; set; } = new List<Horse>();
    public virtual ICollection<Shipment> CustomerShipments { get; set; } = new List<Shipment>();
    public virtual ICollection<Shipment> RequestedShipments { get; set; } = new List<Shipment>();
    public virtual ICollection<Shipment> ApprovedShipments { get; set; } = new List<Shipment>();
    public virtual ICollection<TransportDocument> UploadedDocuments { get; set; } = new List<TransportDocument>();
    public virtual ICollection<DocumentApproval> DocumentApprovals { get; set; } = new List<DocumentApproval>();
}
