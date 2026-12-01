using HorseTransport.BusinessLogic.DTOs;

namespace HorseTransport.BusinessLogic.Services;

public interface IDocumentService
{
    Task<IEnumerable<RegulationDto>> GetRegulationsAsync(string? country = null);
    Task<IEnumerable<TransportDocumentDto>> GetDocumentsAsync(int? shipmentId = null, int? horseId = null, string? status = null);
    Task<TransportDocumentDto?> GetDocumentDetailAsync(int documentId);
    Task<TransportDocumentDto> UploadDocumentAsync(UploadDocumentDto dto, int uploaderId);
    Task<bool> ReviewDocumentAsync(ReviewDocumentDto dto, int specialistId);
    Task<bool> RecordAuthorityApprovalAsync(AuthorityApprovalDto dto, int specialistId);
    Task<ComplianceCheckResultDto> CheckShipmentComplianceAsync(int shipmentId);
}
