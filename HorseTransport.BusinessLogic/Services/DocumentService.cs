using Microsoft.EntityFrameworkCore;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.BusinessLogic.Enums;
using HorseTransport.DataAccess.Entities;
using HorseTransport.DataAccess.Repositories;

namespace HorseTransport.BusinessLogic.Services;

public class DocumentService : IDocumentService
{
    private readonly IUnitOfWork _unitOfWork;

    public DocumentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<RegulationDto>> GetRegulationsAsync(string? country = null)
    {
        var query = _unitOfWork.Regulations.Query();

        if (!string.IsNullOrWhiteSpace(country))
        {
            query = query.Where(r => r.Country.ToLower() == country.Trim().ToLower());
        }

        var list = await query.ToListAsync();

        return list.Select(r => new RegulationDto
        {
            RegulationId = r.RegulationId,
            Country = r.Country,
            DocumentType = r.DocumentType,
            Description = r.Description,
            IsMandatory = r.IsMandatory,
            EffectiveDate = r.EffectiveDate
        });
    }

    public async Task<IEnumerable<TransportDocumentDto>> GetDocumentsAsync(int? shipmentId = null, int? horseId = null, string? status = null)
    {
        var query = _unitOfWork.TransportDocuments.Query()
            .Include(d => d.Horse)
            .Include(d => d.Regulation)
            .Include(d => d.Uploader)
            .Include(d => d.DocumentApprovals)
            .AsQueryable();

        if (shipmentId.HasValue)
            query = query.Where(d => d.ShipmentId == shipmentId.Value);

        if (horseId.HasValue)
            query = query.Where(d => d.HorseId == horseId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(d => d.Status == status);

        var list = await query.OrderByDescending(d => d.CreatedAt).ToListAsync();

        return list.Select(d => MapToDto(d));
    }

    public async Task<TransportDocumentDto?> GetDocumentDetailAsync(int documentId)
    {
        var doc = await _unitOfWork.TransportDocuments.Query()
            .Include(d => d.Horse)
            .Include(d => d.Regulation)
            .Include(d => d.Uploader)
            .Include(d => d.DocumentApprovals)
                .ThenInclude(a => a.Approver)
            .FirstOrDefaultAsync(d => d.DocumentId == documentId);

        return doc != null ? MapToDto(doc) : null;
    }

    public async Task<TransportDocumentDto> UploadDocumentAsync(UploadDocumentDto dto, int uploaderId)
    {
        if (string.IsNullOrWhiteSpace(dto.DocType))
            throw new ArgumentException("Loại giấy tờ không được để trống.");

        if (string.IsNullOrWhiteSpace(dto.FileUrl))
            throw new ArgumentException("Đường dẫn file chứng từ không được để trống.");

        var doc = new TransportDocument
        {
            ShipmentId = dto.ShipmentId,
            HorseId = dto.HorseId,
            RegulationId = dto.RegulationId,
            UploadedBy = uploaderId,
            DocType = dto.DocType.Trim(),
            DocNumber = dto.DocNumber?.Trim(),
            FileUrl = dto.FileUrl.Trim(),
            IssueDate = dto.IssueDate,
            ExpiryDate = dto.ExpiryDate,
            Status = DocumentStatuses.Submitted,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.TransportDocuments.AddAsync(doc);
        await _unitOfWork.CompleteAsync();

        return (await GetDocumentDetailAsync(doc.DocumentId))!;
    }

    public async Task<bool> ReviewDocumentAsync(ReviewDocumentDto dto, int specialistId)
    {
        var doc = await _unitOfWork.TransportDocuments.FirstOrDefaultAsync(d => d.DocumentId == dto.DocumentId);
        if (doc == null) return false;

        doc.Status = dto.Status ?? DocumentStatuses.Approved;
        doc.ReviewerNotes = dto.ReviewerNotes?.Trim();
        if (dto.ExpiryDate.HasValue)
        {
            doc.ExpiryDate = dto.ExpiryDate.Value;
        }

        _unitOfWork.TransportDocuments.Update(doc);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> RecordAuthorityApprovalAsync(AuthorityApprovalDto dto, int specialistId)
    {
        if (string.IsNullOrWhiteSpace(dto.AuthorityName))
            throw new ArgumentException("Tên cơ quan thẩm quyền không được để trống.");

        var doc = await _unitOfWork.TransportDocuments.FirstOrDefaultAsync(d => d.DocumentId == dto.DocumentId);
        if (doc == null) return false;

        var approval = new DocumentApproval
        {
            DocumentId = dto.DocumentId,
            ApprovedBy = specialistId,
            AuthorityName = dto.AuthorityName.Trim(),
            Status = dto.Status ?? AuthorityApprovalStatuses.Approved,
            ApprovalDate = DateTime.UtcNow,
            Notes = dto.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.DocumentApprovals.AddAsync(approval);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<ComplianceCheckResultDto> CheckShipmentComplianceAsync(int shipmentId)
    {
        var shipment = await _unitOfWork.Shipments.Query()
            .Include(s => s.ShipmentHorses)
                .ThenInclude(sh => sh.Horse)
            .Include(s => s.TransportDocuments)
            .FirstOrDefaultAsync(s => s.ShipmentId == shipmentId);

        if (shipment == null)
            throw new KeyNotFoundException($"Không tìm thấy đơn vận chuyển ID = {shipmentId}");

        // Xác định quốc gia điểm đến từ trường DestinationLocation (ví dụ chứa Singapore, Malaysia, Vietnam...)
        string destination = shipment.DestinationLocation.ToLower();
        string matchedCountry = "Vietnam";
        if (destination.Contains("singapore")) matchedCountry = "Singapore";
        else if (destination.Contains("malaysia")) matchedCountry = "Malaysia";

        // Lấy các quy định bắt buộc của quốc gia đó
        var mandatoryRegulations = await _unitOfWork.Regulations.Query()
            .Where(r => r.Country.ToLower() == matchedCountry.ToLower() && r.IsMandatory)
            .ToListAsync();

        var result = new ComplianceCheckResultDto
        {
            ShipmentId = shipmentId,
            TotalRequired = mandatoryRegulations.Count * shipment.ShipmentHorses.Count,
            TotalApproved = 0,
            IsReadyToDepart = false
        };

        bool allCompliant = true;

        foreach (var sh in shipment.ShipmentHorses)
        {
            foreach (var reg in mandatoryRegulations)
            {
                // Tìm document tương ứng của con ngựa này
                var doc = shipment.TransportDocuments.FirstOrDefault(d => 
                    d.HorseId == sh.HorseId && 
                    (d.RegulationId == reg.RegulationId || d.DocType.ToLower() == reg.DocumentType.ToLower()));

                bool isDocApproved = doc != null && doc.Status == DocumentStatuses.Approved;
                bool isExpired = doc?.ExpiryDate.HasValue == true && doc.ExpiryDate.Value < DateTime.UtcNow;

                bool compliant = isDocApproved && !isExpired;
                if (compliant)
                {
                    result.TotalApproved++;
                }
                else
                {
                    allCompliant = false;
                }

                string message = "Đã hợp lệ";
                if (doc == null) message = "Chưa nộp hồ sơ";
                else if (isExpired) message = "Hồ sơ đã hết hạn";
                else if (doc.Status != DocumentStatuses.Approved) message = $"Trạng thái: {doc.Status}";

                result.Items.Add(new ComplianceCheckItemDto
                {
                    HorseId = sh.HorseId,
                    HorseName = sh.Horse?.Name ?? $"Horse #{sh.HorseId}",
                    DocumentType = reg.DocumentType,
                    IsMandatory = true,
                    HasDocument = doc != null,
                    DocumentStatus = doc?.Status,
                    ExpiryDate = doc?.ExpiryDate,
                    IsCompliant = compliant,
                    Message = message
                });
            }
        }

        result.IsReadyToDepart = allCompliant && result.TotalRequired > 0;
        return result;
    }

    private static TransportDocumentDto MapToDto(TransportDocument d)
    {
        return new TransportDocumentDto
        {
            DocumentId = d.DocumentId,
            ShipmentId = d.ShipmentId,
            HorseId = d.HorseId,
            HorseName = d.Horse?.Name ?? string.Empty,
            RegulationId = d.RegulationId,
            RegulationCountry = d.Regulation?.Country,
            UploaderName = d.Uploader?.FullName ?? string.Empty,
            DocType = d.DocType,
            DocNumber = d.DocNumber,
            FileUrl = d.FileUrl,
            IssueDate = d.IssueDate,
            ExpiryDate = d.ExpiryDate,
            Status = d.Status,
            ReviewerNotes = d.ReviewerNotes,
            CreatedAt = d.CreatedAt,
            Approvals = d.DocumentApprovals.Select(a => new DocumentApprovalDto
            {
                ApprovalId = a.ApprovalId,
                DocumentId = a.DocumentId,
                ApproverName = a.Approver?.FullName,
                AuthorityName = a.AuthorityName,
                Status = a.Status,
                ApprovalDate = a.ApprovalDate,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            }).ToList()
        };
    }
}
