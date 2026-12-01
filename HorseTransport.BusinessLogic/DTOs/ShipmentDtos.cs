namespace HorseTransport.BusinessLogic.DTOs;

public class ShipmentHorseSelectionDto
{
    public int HorseId { get; set; }
    public string? StallNumber { get; set; }
    public decimal DeclaredValue { get; set; } = 0;
    public string DeclaredCurrency { get; set; } = "VND"; // VND or USD
    public string InsurancePackage { get; set; } = "basic"; // basic, standard, premium
    public string? Notes { get; set; }
}

public class CreateShipmentRequestDto
{
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string? ContactAddress { get; set; }
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public string TransportMode { get; set; } = "air"; // air, road
    public string BookingType { get; set; } = "dedicated_charter"; // dedicated_charter
    public DateTime? DepartureDate { get; set; }
    public string? SpecialRequirements { get; set; }

    public List<ShipmentHorseSelectionDto> SelectedHorses { get; set; } = new();
}

public class ShipmentHorseDto
{
    public int ShipmentHorseId { get; set; }
    public int HorseId { get; set; }
    public string HorseName { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public string? MicrochipNo { get; set; }
    public string? PassportNo { get; set; }
    public string? StallNumber { get; set; }
    public decimal DeclaredValue { get; set; }
    public string DeclaredCurrency { get; set; } = "VND";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal DeclaredValueVnd { get; set; }
    public string InsurancePackage { get; set; } = "basic";
    public decimal InsuranceFee { get; set; }
    public decimal MaxCompensation { get; set; }
    public bool EmergencyVetCovered { get; set; }
    public string? Notes { get; set; }
}

public class ShipmentDto
{
    public int ShipmentId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public int RequestedHorseCount { get; set; }
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public string TransportMode { get; set; } = "air";
    public string BookingType { get; set; } = "dedicated_charter";
    public DateTime RequestedDate { get; set; }
    public DateTime? DepartureDate { get; set; }
    public string Status { get; set; } = "requested";
    public decimal? StallUnitPrice { get; set; }
    public decimal? TransportCost { get; set; }
    public decimal InsuranceFee { get; set; }
    public decimal TotalCost { get; set; }
    public string? SpecialRequirements { get; set; }
    public string? RejectionReason { get; set; }
    public string? ChangeRequestNotes { get; set; }
    public string? ApproverName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ShipmentDetailDto : ShipmentDto
{
    public List<ShipmentHorseDto> Horses { get; set; } = new();
    public List<ShipmentBookingRevisionDto> BookingRevisions { get; set; } = new();
    public List<TransportDocumentDto> Documents { get; set; } = new();
}

public class ShipmentApprovalDto
{
    public int ShipmentId { get; set; }
    public decimal? StallUnitPrice { get; set; } // If shared_stall
    public decimal? TransportCost { get; set; }   // If dedicated_charter or calculated freight
}

public class ShipmentRejectionDto
{
    public int ShipmentId { get; set; }
    public string RejectionReason { get; set; } = string.Empty;
}

public class ShipmentChangeRequestDto
{
    public int ShipmentId { get; set; }
    public string ChangeRequestNotes { get; set; } = string.Empty;
}

public class ShipmentBookingRevisionDto
{
    public int RevisionId { get; set; }
    public int ShipmentId { get; set; }
    public string ChangedByName { get; set; } = string.Empty;
    public string PreviousBookingType { get; set; } = string.Empty;
    public string BookingType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
