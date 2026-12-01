using HorseTransport.BusinessLogic.DTOs;

namespace HorseTransport.BusinessLogic.Services;

public interface IHorseService
{
    Task<IEnumerable<HorseDto>> GetHorsesByOwnerAsync(int ownerId);
    Task<HorseDto?> GetHorseByIdAsync(int horseId);
    Task<HorseDto> CreateHorseAsync(CreateHorseDto dto, int ownerId);
    Task<bool> UpdateHorseAsync(int horseId, CreateHorseDto dto, int ownerId);
    Task<bool> DeleteHorseAsync(int horseId, int ownerId);
}
