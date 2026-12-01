namespace HorseTransport.DataAccess.Entities;

public class Regulation
{
    public int RegulationId { get; set; }
    public string Country { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsMandatory { get; set; } = true;
    public DateTime? EffectiveDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<TransportDocument> TransportDocuments { get; set; } = new List<TransportDocument>();
}
