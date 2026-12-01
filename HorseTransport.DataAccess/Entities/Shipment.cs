namespace HorseTransport.DataAccess.Entities;

public class Shipment
{
    public int ShipmentId { get; set; }
    public int CustomerId { get; set; }
    public int RequestedBy { get; set; }
    public int? ApprovedBy { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string? ContactAddress { get; set; }
    public int RequestedHorseCount { get; set; } = 1;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public string TransportMode { get; set; } = "air"; // air, road
    public string BookingType { get; set; } = "dedicated_charter"; // dedicated_charter
    public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
    public DateTime? DepartureDate { get; set; }
    public string? SpecialRequirements { get; set; }
    public string? RejectionReason { get; set; }
    public string? ChangeRequestNotes { get; set; }
    public string Status { get; set; } = "requested"; // requested, change_requested, approved, rejected, cancelled
    public decimal? StallUnitPrice { get; set; }
    public decimal? TransportCost { get; set; }
    public decimal InsuranceFee { get; set; } = 0;
    public decimal TotalCost { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public virtual User Customer { get; set; } = null!;
    public virtual User Requester { get; set; } = null!;
    public virtual User? Approver { get; set; }
    public virtual ICollection<ShipmentHorse> ShipmentHorses { get; set; } = new List<ShipmentHorse>();
    public virtual ICollection<ShipmentBookingRevision> BookingRevisions { get; set; } = new List<ShipmentBookingRevision>();
    public virtual ICollection<TransportDocument> TransportDocuments { get; set; } = new List<TransportDocument>();
}
