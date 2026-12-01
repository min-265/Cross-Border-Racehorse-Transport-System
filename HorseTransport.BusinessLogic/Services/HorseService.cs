using Microsoft.EntityFrameworkCore;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.DataAccess.Entities;
using HorseTransport.DataAccess.Repositories;

namespace HorseTransport.BusinessLogic.Services;

public class HorseService : IHorseService
{
    private readonly IUnitOfWork _unitOfWork;

    public HorseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<HorseDto>> GetHorsesByOwnerAsync(int ownerId)
    {
        var horses = await _unitOfWork.Horses.Query()
            .Include(h => h.Owner)
            .Where(h => h.OwnerId == ownerId && h.Status != "deceased" && h.Status != "retired")
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();

        return horses.Select(h => MapToDto(h));
    }

    public async Task<HorseDto?> GetHorseByIdAsync(int horseId)
    {
        var horse = await _unitOfWork.Horses.Query()
            .Include(h => h.Owner)
            .FirstOrDefaultAsync(h => h.HorseId == horseId);

        return horse != null ? MapToDto(horse) : null;
    }

    public async Task<HorseDto> CreateHorseAsync(CreateHorseDto dto, int ownerId)
    {
        string? chip = string.IsNullOrWhiteSpace(dto.MicrochipNo) ? null : dto.MicrochipNo.Trim();
        string? passport = string.IsNullOrWhiteSpace(dto.PassportNo) ? null : dto.PassportNo.Trim();

        if (chip != null)
        {
            var existingChip = await _unitOfWork.Horses.FirstOrDefaultAsync(h => h.MicrochipNo == chip);
            if (existingChip != null)
            {
                if (existingChip.Status == "retired")
                {
                    // Nếu con ngựa mang chip này trước đó đã bị xóa (retired), ta tái kích hoạt và cập nhật thông tin mới
                    existingChip.OwnerId = ownerId;
                    existingChip.Name = dto.Name.Trim();
                    existingChip.Breed = dto.Breed?.Trim();
                    existingChip.Gender = dto.Gender ?? "gelding";
                    existingChip.DateOfBirth = dto.DateOfBirth;
                    existingChip.Age = dto.Age;
                    existingChip.PassportNo = passport;
                    existingChip.Color = dto.Color?.Trim();
                    existingChip.Weight = dto.Weight?.Trim();
                    existingChip.MedicalStatus = dto.MedicalStatus?.Trim();
                    existingChip.SpecialRequirements = dto.SpecialRequirements?.Trim();
                    existingChip.Status = "active";
                    existingChip.CreatedAt = DateTime.UtcNow;

                    _unitOfWork.Horses.Update(existingChip);
                    await _unitOfWork.CompleteAsync();
                    return MapToDto(existingChip);
                }
                else
                {
                    throw new InvalidOperationException($"Mã số vi mạch (Microchip) '{chip}' đã được đăng ký cho ngựa '{existingChip.Name}'. Vui lòng kiểm tra lại.");
                }
            }
        }

        if (passport != null)
        {
            var existingPass = await _unitOfWork.Horses.FirstOrDefaultAsync(h => h.PassportNo == passport && h.Status == "active");
            if (existingPass != null)
            {
                throw new InvalidOperationException($"Số hộ chiếu '{passport}' đã được đăng ký cho ngựa '{existingPass.Name}'.");
            }
        }

        var horse = new Horse
        {
            OwnerId = ownerId,
            Name = dto.Name.Trim(),
            Breed = dto.Breed?.Trim(),
            Gender = dto.Gender ?? "gelding",
            DateOfBirth = dto.DateOfBirth,
            Age = dto.Age,
            MicrochipNo = chip,
            PassportNo = passport,
            Color = dto.Color?.Trim(),
            Weight = dto.Weight?.Trim(),
            MedicalStatus = dto.MedicalStatus?.Trim(),
            SpecialRequirements = dto.SpecialRequirements?.Trim(),
            Status = "active",
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Horses.AddAsync(horse);
        await _unitOfWork.CompleteAsync();

        return MapToDto(horse);
    }

    public async Task<bool> UpdateHorseAsync(int horseId, CreateHorseDto dto, int ownerId)
    {
        var horse = await _unitOfWork.Horses.FirstOrDefaultAsync(h => h.HorseId == horseId && h.OwnerId == ownerId);
        if (horse == null) return false;

        string? chip = string.IsNullOrWhiteSpace(dto.MicrochipNo) ? null : dto.MicrochipNo.Trim();
        string? passport = string.IsNullOrWhiteSpace(dto.PassportNo) ? null : dto.PassportNo.Trim();

        if (chip != null)
        {
            var duplicateChip = await _unitOfWork.Horses.FirstOrDefaultAsync(h => h.MicrochipNo == chip && h.HorseId != horseId && h.Status == "active");
            if (duplicateChip != null)
            {
                throw new InvalidOperationException($"Mã số vi mạch (Microchip) '{chip}' đã được dùng cho con ngựa khác ('{duplicateChip.Name}').");
            }
        }

        if (passport != null)
        {
            var duplicatePass = await _unitOfWork.Horses.FirstOrDefaultAsync(h => h.PassportNo == passport && h.HorseId != horseId && h.Status == "active");
            if (duplicatePass != null)
            {
                throw new InvalidOperationException($"Số hộ chiếu '{passport}' đã được dùng cho con ngựa khác ('{duplicatePass.Name}').");
            }
        }

        horse.Name = dto.Name.Trim();
        horse.Breed = dto.Breed?.Trim();
        horse.Gender = dto.Gender ?? horse.Gender;
        horse.DateOfBirth = dto.DateOfBirth;
        horse.Age = dto.Age;
        horse.MicrochipNo = chip;
        horse.PassportNo = passport;
        horse.Color = dto.Color?.Trim();
        horse.Weight = dto.Weight?.Trim();
        horse.MedicalStatus = dto.MedicalStatus?.Trim();
        horse.SpecialRequirements = dto.SpecialRequirements?.Trim();

        _unitOfWork.Horses.Update(horse);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> DeleteHorseAsync(int horseId, int ownerId)
    {
        var horse = await _unitOfWork.Horses.FirstOrDefaultAsync(h => h.HorseId == horseId && h.OwnerId == ownerId);
        if (horse == null) return false;

        bool hasShipments = await _unitOfWork.ShipmentHorses.Query().AnyAsync(sh => sh.HorseId == horseId);
        if (!hasShipments)
        {
            // Nếu ngựa chưa từng được xếp vào chuyến vận chuyển nào, xóa hẳn khỏi CSDL
            _unitOfWork.Horses.Remove(horse);
        }
        else
        {
            // Nếu đã từng có chuyến vận chuyển trong lịch sử, soft-delete và đánh dấu để giải phóng mã vi mạch
            horse.Status = "retired";
            if (!string.IsNullOrEmpty(horse.MicrochipNo) && !horse.MicrochipNo.Contains("_del_"))
            {
                horse.MicrochipNo = $"{horse.MicrochipNo}_del_{horseId}";
            }
            if (!string.IsNullOrEmpty(horse.PassportNo) && !horse.PassportNo.Contains("_del_"))
            {
                horse.PassportNo = $"{horse.PassportNo}_del_{horseId}";
            }
            _unitOfWork.Horses.Update(horse);
        }

        await _unitOfWork.CompleteAsync();
        return true;
    }

    private static HorseDto MapToDto(Horse h)
    {
        return new HorseDto
        {
            HorseId = h.HorseId,
            OwnerId = h.OwnerId,
            OwnerName = h.Owner?.FullName ?? string.Empty,
            Name = h.Name,
            Breed = h.Breed,
            Gender = h.Gender,
            DateOfBirth = h.DateOfBirth,
            Age = h.Age,
            MicrochipNo = h.MicrochipNo,
            PassportNo = h.PassportNo,
            Color = h.Color,
            Weight = h.Weight,
            MedicalStatus = h.MedicalStatus,
            SpecialRequirements = h.SpecialRequirements,
            Status = h.Status
        };
    }
}
