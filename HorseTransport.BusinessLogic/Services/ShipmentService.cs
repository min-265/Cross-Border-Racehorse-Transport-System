using Microsoft.EntityFrameworkCore;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.BusinessLogic.Enums;
using HorseTransport.DataAccess.Entities;
using HorseTransport.DataAccess.Repositories;

namespace HorseTransport.BusinessLogic.Services;

public class ShipmentService : IShipmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInsuranceCalculatorService _insuranceCalculator;

    public ShipmentService(IUnitOfWork unitOfWork, IInsuranceCalculatorService insuranceCalculator)
    {
        _unitOfWork = unitOfWork;
        _insuranceCalculator = insuranceCalculator;
    }

    public async Task<ShipmentDto> CreateShipmentAsync(CreateShipmentRequestDto dto, int customerId)
    {
        if (dto.SelectedHorses == null || dto.SelectedHorses.Count == 0)
            throw new ArgumentException("Đơn vận chuyển phải có ít nhất 1 con ngựa.");

        if (string.IsNullOrWhiteSpace(dto.OriginLocation) || string.IsNullOrWhiteSpace(dto.DestinationLocation))
            throw new ArgumentException("Nơi xuất phát và nơi đến không được để trống.");

        // 1. Khởi tạo đối tượng Shipment
        var shipment = new Shipment
        {
            CustomerId = customerId,
            RequestedBy = customerId,
            ContactName = dto.ContactName.Trim(),
            ContactPhone = dto.ContactPhone.Trim(),
            ContactEmail = dto.ContactEmail.Trim(),
            ContactAddress = dto.ContactAddress?.Trim(),
            RequestedHorseCount = dto.SelectedHorses.Count,
            OriginLocation = dto.OriginLocation.Trim(),
            DestinationLocation = dto.DestinationLocation.Trim(),
            TransportMode = dto.TransportMode ?? TransportModes.Air,
            BookingType = BookingTypes.DedicatedCharter,
            RequestedDate = DateTime.UtcNow,
            DepartureDate = dto.DepartureDate,
            SpecialRequirements = dto.SpecialRequirements?.Trim(),
            Status = ShipmentStatuses.Requested,
            InsuranceFee = 0,
            TotalCost = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // 2. Tính bảo hiểm và tạo chi tiết ShipmentHorse cho từng ngựa
        decimal totalInsuranceFee = 0;
        int stallIndex = 1;

        foreach (var horseSelection in dto.SelectedHorses)
        {
            var (declaredVnd, fee, maxComp, emergencyVet) = _insuranceCalculator.CalculateInsurance(
                horseSelection.DeclaredValue,
                horseSelection.DeclaredCurrency ?? "VND",
                horseSelection.InsurancePackage ?? "basic");

            totalInsuranceFee += fee;

            var shipmentHorse = new ShipmentHorse
            {
                HorseId = horseSelection.HorseId,
                StallNumber = horseSelection.StallNumber ?? $"STALL-{stallIndex++}",
                DeclaredValue = horseSelection.DeclaredValue,
                DeclaredCurrency = horseSelection.DeclaredCurrency ?? "VND",
                ExchangeRate = (horseSelection.DeclaredCurrency?.ToUpper() == "USD") ? 25400m : 1.0m,
                DeclaredValueVnd = declaredVnd,
                InsurancePackage = horseSelection.InsurancePackage ?? InsurancePackages.Basic,
                InsuranceFee = fee,
                MaxCompensation = maxComp,
                EmergencyVetCovered = emergencyVet,
                InsurancePolicyVersion = "equine-v1",
                Notes = horseSelection.Notes
            };

            shipment.ShipmentHorses.Add(shipmentHorse);
        }

        shipment.InsuranceFee = totalInsuranceFee;
        shipment.TotalCost = totalInsuranceFee; // Tạm tính cước freight chưa có do Manager chưa duyệt

        await _unitOfWork.Shipments.AddAsync(shipment);
        await _unitOfWork.CompleteAsync();

        return await GetShipmentByIdAsync(shipment.ShipmentId) 
            ?? throw new InvalidOperationException("Không thể lấy dữ liệu đơn vừa tạo.");
    }

    public async Task<IEnumerable<ShipmentDto>> GetShipmentsAsync(int? customerId = null, string? status = null)
    {
        var query = _unitOfWork.Shipments.Query()
            .Include(s => s.Customer)
            .Include(s => s.Approver)
            .AsQueryable();

        if (customerId.HasValue)
        {
            query = query.Where(s => s.CustomerId == customerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(s => s.Status == status);
        }

        var shipments = await query.OrderByDescending(s => s.CreatedAt).ToListAsync();

        return shipments.Select(s => MapToDto(s));
    }

    public async Task<ShipmentDetailDto?> GetShipmentDetailAsync(int shipmentId)
    {
        var shipment = await _unitOfWork.Shipments.Query()
            .Include(s => s.Customer)
            .Include(s => s.Approver)
            .Include(s => s.ShipmentHorses)
                .ThenInclude(sh => sh.Horse)
            .Include(s => s.BookingRevisions)
                .ThenInclude(br => br.Changer)
            .Include(s => s.TransportDocuments)
                .ThenInclude(td => td.Horse)
            .Include(s => s.TransportDocuments)
                .ThenInclude(td => td.Regulation)
            .Include(s => s.TransportDocuments)
                .ThenInclude(td => td.DocumentApprovals)
            .FirstOrDefaultAsync(s => s.ShipmentId == shipmentId);

        if (shipment == null) return null;

        var detail = new ShipmentDetailDto
        {
            ShipmentId = shipment.ShipmentId,
            CustomerId = shipment.CustomerId,
            CustomerName = shipment.Customer?.FullName ?? string.Empty,
            ContactName = shipment.ContactName,
            ContactPhone = shipment.ContactPhone,
            ContactEmail = shipment.ContactEmail,
            RequestedHorseCount = shipment.RequestedHorseCount,
            OriginLocation = shipment.OriginLocation,
            DestinationLocation = shipment.DestinationLocation,
            TransportMode = shipment.TransportMode,
            BookingType = shipment.BookingType,
            RequestedDate = shipment.RequestedDate,
            DepartureDate = shipment.DepartureDate,
            Status = shipment.Status,
            StallUnitPrice = shipment.StallUnitPrice,
            TransportCost = shipment.TransportCost,
            InsuranceFee = shipment.InsuranceFee,
            TotalCost = shipment.TotalCost,
            SpecialRequirements = shipment.SpecialRequirements,
            RejectionReason = shipment.RejectionReason,
            ChangeRequestNotes = shipment.ChangeRequestNotes,
            ApproverName = shipment.Approver?.FullName,
            CreatedAt = shipment.CreatedAt,
            Horses = shipment.ShipmentHorses.Select(sh => new ShipmentHorseDto
            {
                ShipmentHorseId = sh.ShipmentHorseId,
                HorseId = sh.HorseId,
                HorseName = sh.Horse?.Name ?? string.Empty,
                Breed = sh.Horse?.Breed,
                MicrochipNo = sh.Horse?.MicrochipNo,
                PassportNo = sh.Horse?.PassportNo,
                StallNumber = sh.StallNumber,
                DeclaredValue = sh.DeclaredValue,
                DeclaredCurrency = sh.DeclaredCurrency,
                ExchangeRate = sh.ExchangeRate,
                DeclaredValueVnd = sh.DeclaredValueVnd,
                InsurancePackage = sh.InsurancePackage,
                InsuranceFee = sh.InsuranceFee,
                MaxCompensation = sh.MaxCompensation,
                EmergencyVetCovered = sh.EmergencyVetCovered,
                Notes = sh.Notes
            }).ToList(),
            BookingRevisions = shipment.BookingRevisions.Select(br => new ShipmentBookingRevisionDto
            {
                RevisionId = br.RevisionId,
                ShipmentId = br.ShipmentId,
                ChangedByName = br.Changer?.FullName ?? string.Empty,
                PreviousBookingType = br.PreviousBookingType,
                BookingType = br.BookingType,
                CreatedAt = br.CreatedAt
            }).ToList(),
            Documents = shipment.TransportDocuments.Select(td => new TransportDocumentDto
            {
                DocumentId = td.DocumentId,
                ShipmentId = td.ShipmentId,
                HorseId = td.HorseId,
                HorseName = td.Horse?.Name ?? string.Empty,
                RegulationId = td.RegulationId,
                RegulationCountry = td.Regulation?.Country,
                DocType = td.DocType,
                DocNumber = td.DocNumber,
                FileUrl = td.FileUrl,
                IssueDate = td.IssueDate,
                ExpiryDate = td.ExpiryDate,
                Status = td.Status,
                ReviewerNotes = td.ReviewerNotes,
                CreatedAt = td.CreatedAt
            }).ToList()
        };

        return detail;
    }

    public async Task<bool> ApproveShipmentAsync(ShipmentApprovalDto dto, int managerId)
    {
        var shipment = await _unitOfWork.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == dto.ShipmentId);
        if (shipment == null) return false;

        if (shipment.Status != ShipmentStatuses.Requested && shipment.Status != ShipmentStatuses.ChangeRequested)
            throw new InvalidOperationException($"Chỉ có thể duyệt đơn ở trạng thái 'requested' hoặc 'change_requested'. Trạng thái hiện tại: {shipment.Status}");

        if (!dto.TransportCost.HasValue || dto.TransportCost.Value <= 0)
            throw new ArgumentException("Đơn vận chuyển bao chuyến (Dedicated Charter) yêu cầu nhập tổng cước vận chuyển (Transport Cost) lớn hơn 0.");

        decimal calculatedFreight = dto.TransportCost.Value;

        shipment.BookingType = BookingTypes.DedicatedCharter;
        shipment.StallUnitPrice = null;
        shipment.TransportCost = calculatedFreight;
        shipment.TotalCost = calculatedFreight + shipment.InsuranceFee;
        shipment.Status = ShipmentStatuses.Approved;
        shipment.ApprovedBy = managerId;
        shipment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Shipments.Update(shipment);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> RejectShipmentAsync(ShipmentRejectionDto dto, int managerId)
    {
        if (string.IsNullOrWhiteSpace(dto.RejectionReason))
            throw new ArgumentException("Vui lòng nhập lý do từ chối đơn.");

        var shipment = await _unitOfWork.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == dto.ShipmentId);
        if (shipment == null) return false;

        if (shipment.Status != ShipmentStatuses.Requested && shipment.Status != ShipmentStatuses.ChangeRequested)
            throw new InvalidOperationException("Chỉ có thể từ chối đơn đang chờ duyệt.");

        shipment.Status = ShipmentStatuses.Rejected;
        shipment.RejectionReason = dto.RejectionReason.Trim();
        shipment.ApprovedBy = managerId;
        shipment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Shipments.Update(shipment);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> RequestChangesAsync(ShipmentChangeRequestDto dto, int managerId)
    {
        if (string.IsNullOrWhiteSpace(dto.ChangeRequestNotes))
            throw new ArgumentException("Vui lòng nhập nội dung yêu cầu khách hàng chỉnh sửa.");

        var shipment = await _unitOfWork.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == dto.ShipmentId);
        if (shipment == null) return false;

        if (shipment.Status != ShipmentStatuses.Requested)
            throw new InvalidOperationException("Chỉ có thể yêu cầu chỉnh sửa đối với đơn đang ở trạng thái 'requested'.");

        shipment.Status = ShipmentStatuses.ChangeRequested;
        shipment.ChangeRequestNotes = dto.ChangeRequestNotes.Trim();
        shipment.TransportCost = null;
        shipment.StallUnitPrice = null;
        shipment.TotalCost = shipment.InsuranceFee; // Xóa cước cũ, chỉ giữ bảo hiểm
        shipment.ApprovedBy = managerId;
        shipment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Shipments.Update(shipment);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> UpdateChangeRequestedShipmentAsync(int shipmentId, CreateShipmentRequestDto dto, int customerId)
    {
        var shipment = await _unitOfWork.Shipments.Query()
            .Include(s => s.ShipmentHorses)
            .FirstOrDefaultAsync(s => s.ShipmentId == shipmentId && s.CustomerId == customerId);

        if (shipment == null) return false;

        if (shipment.Status != ShipmentStatuses.ChangeRequested)
            throw new InvalidOperationException("Chỉ có thể cập nhật đơn khi đang ở trạng thái 'change_requested'.");

        // Ghi nhận lịch sử nếu thay đổi BookingType
        if (dto.BookingType != null && dto.BookingType != shipment.BookingType)
        {
            var revision = new ShipmentBookingRevision
            {
                ShipmentId = shipment.ShipmentId,
                ChangedBy = customerId,
                PreviousBookingType = shipment.BookingType,
                BookingType = dto.BookingType,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.ShipmentBookingRevisions.AddAsync(revision);
            shipment.BookingType = dto.BookingType;
        }

        shipment.ContactName = dto.ContactName.Trim();
        shipment.ContactPhone = dto.ContactPhone.Trim();
        shipment.ContactEmail = dto.ContactEmail.Trim();
        shipment.ContactAddress = dto.ContactAddress?.Trim();
        shipment.OriginLocation = dto.OriginLocation.Trim();
        shipment.DestinationLocation = dto.DestinationLocation.Trim();
        shipment.TransportMode = dto.TransportMode ?? shipment.TransportMode;
        shipment.DepartureDate = dto.DepartureDate;
        shipment.SpecialRequirements = dto.SpecialRequirements?.Trim();

        // Cập nhật lại danh sách ngựa & bảo hiểm nếu có
        if (dto.SelectedHorses != null && dto.SelectedHorses.Count > 0)
        {
            _unitOfWork.ShipmentHorses.RemoveRange(shipment.ShipmentHorses);
            shipment.ShipmentHorses.Clear();

            decimal totalInsuranceFee = 0;
            int stallIndex = 1;
            foreach (var h in dto.SelectedHorses)
            {
                var (declaredVnd, fee, maxComp, emergencyVet) = _insuranceCalculator.CalculateInsurance(
                    h.DeclaredValue, 
                    h.DeclaredCurrency ?? "VND", 
                    h.InsurancePackage ?? "basic");

                totalInsuranceFee += fee;

                shipment.ShipmentHorses.Add(new ShipmentHorse
                {
                    ShipmentId = shipment.ShipmentId,
                    HorseId = h.HorseId,
                    StallNumber = h.StallNumber ?? $"STALL-{stallIndex++}",
                    DeclaredValue = h.DeclaredValue,
                    DeclaredCurrency = h.DeclaredCurrency ?? "VND",
                    ExchangeRate = (h.DeclaredCurrency?.ToUpper() == "USD") ? 25400m : 1.0m,
                    DeclaredValueVnd = declaredVnd,
                    InsurancePackage = h.InsurancePackage ?? InsurancePackages.Basic,
                    InsuranceFee = fee,
                    MaxCompensation = maxComp,
                    EmergencyVetCovered = emergencyVet,
                    InsurancePolicyVersion = "equine-v1",
                    Notes = h.Notes
                });
            }

            shipment.RequestedHorseCount = dto.SelectedHorses.Count;
            shipment.InsuranceFee = totalInsuranceFee;
            shipment.TotalCost = totalInsuranceFee;
        }

        // Chuyển lại trạng thái 'requested' để Manager duyệt lại
        shipment.Status = ShipmentStatuses.Requested;
        shipment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Shipments.Update(shipment);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> CancelShipmentAsync(int shipmentId, int customerId)
    {
        var shipment = await _unitOfWork.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == shipmentId && s.CustomerId == customerId);
        if (shipment == null) return false;

        if (shipment.Status == ShipmentStatuses.Cancelled)
            throw new InvalidOperationException("Đơn hàng này đã được hủy trước đó.");

        shipment.Status = ShipmentStatuses.Cancelled;
        shipment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Shipments.Update(shipment);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    private async Task<ShipmentDto?> GetShipmentByIdAsync(int shipmentId)
    {
        var shipment = await _unitOfWork.Shipments.Query()
            .Include(s => s.Customer)
            .Include(s => s.Approver)
            .FirstOrDefaultAsync(s => s.ShipmentId == shipmentId);

        return shipment != null ? MapToDto(shipment) : null;
    }

    private static ShipmentDto MapToDto(Shipment s)
    {
        return new ShipmentDto
        {
            ShipmentId = s.ShipmentId,
            CustomerId = s.CustomerId,
            CustomerName = s.Customer?.FullName ?? string.Empty,
            ContactName = s.ContactName,
            ContactPhone = s.ContactPhone,
            ContactEmail = s.ContactEmail,
            RequestedHorseCount = s.RequestedHorseCount,
            OriginLocation = s.OriginLocation,
            DestinationLocation = s.DestinationLocation,
            TransportMode = s.TransportMode,
            BookingType = s.BookingType,
            RequestedDate = s.RequestedDate,
            DepartureDate = s.DepartureDate,
            Status = s.Status,
            StallUnitPrice = s.StallUnitPrice,
            TransportCost = s.TransportCost,
            InsuranceFee = s.InsuranceFee,
            TotalCost = s.TotalCost,
            SpecialRequirements = s.SpecialRequirements,
            RejectionReason = s.RejectionReason,
            ChangeRequestNotes = s.ChangeRequestNotes,
            ApproverName = s.Approver?.FullName,
            CreatedAt = s.CreatedAt
        };
    }
}
