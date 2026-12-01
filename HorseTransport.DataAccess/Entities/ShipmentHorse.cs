namespace HorseTransport.DataAccess.Entities;

public class ShipmentHorse
{
    public int ShipmentHorseId { get; set; }
    public int ShipmentId { get; set; }
    public int HorseId { get; set; }
    public string? StallNumber { get; set; }
    public decimal DeclaredValue { get; set; } = 0;
    public string DeclaredCurrency { get; set; } = "VND";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal DeclaredValueVnd { get; set; } = 0;
    public string InsurancePackage { get; set; } = "basic"; // basic, standard, premium
    public decimal InsuranceFee { get; set; } = 0;
    public decimal MaxCompensation { get; set; } = 50000000;
    public bool EmergencyVetCovered { get; set; } = false;
    public string InsurancePolicyVersion { get; set; } = "equine-v1";
    public string? Notes { get; set; }

    public virtual Shipment Shipment { get; set; } = null!;
    public virtual Horse Horse { get; set; } = null!;
}
