namespace HorseTransport.BusinessLogic.DTOs;

public class RegulationDto
{
    public int RegulationId { get; set; }
    public string Country { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsMandatory { get; set; } = true;
    public DateTime? EffectiveDate { get; set; }
}

public class DocumentApprovalDto
{
    public int ApprovalId { get; set; }
    public int DocumentId { get; set; }
    public string? ApproverName { get; set; }
    public string AuthorityName { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
    public DateTime? ApprovalDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class TransportDocumentDto
{
    public int DocumentId { get; set; }
    public int? ShipmentId { get; set; }
    public int HorseId { get; set; }
    public string HorseName { get; set; } = string.Empty;
    public int? RegulationId { get; set; }
    public string? RegulationCountry { get; set; }
    public string UploaderName { get; set; } = string.Empty;
    public string DocType { get; set; } = string.Empty;
    public string? DocNumber { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Status { get; set; } = "submitted";
    public string? ReviewerNotes { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<DocumentApprovalDto> Approvals { get; set; } = new();
}

public class UploadDocumentDto
{
    public int? ShipmentId { get; set; }
    public int HorseId { get; set; }
    public int? RegulationId { get; set; }
    public string DocType { get; set; } = string.Empty;
    public string? DocNumber { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
}

public class ReviewDocumentDto
{
    public int DocumentId { get; set; }
    public string Status { get; set; } = "approved"; // approved, rejected, expired
    public string? ReviewerNotes { get; set; }
    public DateTime? ExpiryDate { get; set; }
}

public class AuthorityApprovalDto
{
    public int DocumentId { get; set; }
    public string AuthorityName { get; set; } = string.Empty;
    public string Status { get; set; } = "approved"; // pending, approved, rejected
    public string? Notes { get; set; }
}

public class ComplianceCheckItemDto
{
    public int HorseId { get; set; }
    public string HorseName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public bool HasDocument { get; set; }
    public string? DocumentStatus { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public bool IsCompliant { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ComplianceCheckResultDto
{
    public int ShipmentId { get; set; }
    public bool IsReadyToDepart { get; set; }
    public int TotalRequired { get; set; }
    public int TotalApproved { get; set; }
    public List<ComplianceCheckItemDto> Items { get; set; } = new();
}
