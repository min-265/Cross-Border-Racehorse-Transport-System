using HorseTransport.BusinessLogic.DTOs;

namespace HorseTransport.BusinessLogic.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    Task<RegisterResponseDto> RegisterCustomerAsync(RegisterCustomerRequestDto request);
    Task<UserDto?> GetUserByIdAsync(int userId);
    Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string roleName);
}
