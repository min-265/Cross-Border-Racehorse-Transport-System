namespace HorseTransport.DataAccess.Entities;

public class ShipmentBookingRevision
{
    public int RevisionId { get; set; }
    public int ShipmentId { get; set; }
    public int ChangedBy { get; set; }
    public string PreviousBookingType { get; set; } = string.Empty;
    public string BookingType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual Shipment Shipment { get; set; } = null!;
    public virtual User Changer { get; set; } = null!;
}
