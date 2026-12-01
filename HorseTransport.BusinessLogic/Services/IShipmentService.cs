using HorseTransport.BusinessLogic.DTOs;

namespace HorseTransport.BusinessLogic.Services;

public interface IShipmentService
{
    Task<ShipmentDto> CreateShipmentAsync(CreateShipmentRequestDto dto, int customerId);
    Task<IEnumerable<ShipmentDto>> GetShipmentsAsync(int? customerId = null, string? status = null);
    Task<ShipmentDetailDto?> GetShipmentDetailAsync(int shipmentId);
    Task<bool> ApproveShipmentAsync(ShipmentApprovalDto dto, int managerId);
    Task<bool> RejectShipmentAsync(ShipmentRejectionDto dto, int managerId);
    Task<bool> RequestChangesAsync(ShipmentChangeRequestDto dto, int managerId);
    Task<bool> UpdateChangeRequestedShipmentAsync(int shipmentId, CreateShipmentRequestDto dto, int customerId);
    Task<bool> CancelShipmentAsync(int shipmentId, int customerId);
}
