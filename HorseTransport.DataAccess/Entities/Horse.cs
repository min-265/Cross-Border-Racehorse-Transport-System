namespace HorseTransport.DataAccess.Entities;

public class Horse
{
    public int HorseId { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public string Gender { get; set; } = "gelding";
    public DateTime? DateOfBirth { get; set; }
    public int? Age { get; set; }
    public string? MicrochipNo { get; set; }
    public string? PassportNo { get; set; }
    public string? Color { get; set; }
    public string? Weight { get; set; }
    public string? MedicalStatus { get; set; }
    public string? SpecialRequirements { get; set; }
    public string Status { get; set; } = "active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual User Owner { get; set; } = null!;
    public virtual ICollection<ShipmentHorse> ShipmentHorses { get; set; } = new List<ShipmentHorse>();
    public virtual ICollection<TransportDocument> TransportDocuments { get; set; } = new List<TransportDocument>();
}
