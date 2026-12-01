namespace HorseTransport.BusinessLogic.DTOs;

public class HorseDto
{
    public int HorseId { get; set; }
    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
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
}

public class CreateHorseDto
{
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
}
