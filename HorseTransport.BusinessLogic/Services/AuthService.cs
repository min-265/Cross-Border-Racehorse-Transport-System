using Microsoft.EntityFrameworkCore;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.BusinessLogic.Enums;
using HorseTransport.DataAccess.Entities;
using HorseTransport.DataAccess.Repositories;

namespace HorseTransport.BusinessLogic.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Vui lòng nhập đầy đủ Email và Mật khẩu."
            };
        }

        var user = await _unitOfWork.Users.Query()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.Trim().ToLower());

        if (user == null)
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Tài khoản không tồn tại trên hệ thống."
            };
        }

        if (user.Status != "active")
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Tài khoản hiện đang bị khóa hoặc ngừng hoạt động."
            };
        }

        if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
        {
            return new LoginResponseDto
            {
                Success = false,
                Message = "Mật khẩu không chính xác."
            };
        }

        return new LoginResponseDto
        {
            Success = true,
            Message = "Đăng nhập thành công.",
            User = new UserDto
            {
                UserId = user.UserId,
                RoleId = user.RoleId,
                RoleName = user.Role.RoleName,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Status = user.Status
            }
        };
    }

    public async Task<RegisterResponseDto> RegisterCustomerAsync(RegisterCustomerRequestDto request)
    {
        // 1. Kiểm tra trường rỗng
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return new RegisterResponseDto { Success = false, Message = "Vui lòng nhập Họ và Tên (Full Name)." };
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return new RegisterResponseDto { Success = false, Message = "Vui lòng nhập Email." };
        }

        if (!request.Email.Contains("@") || !request.Email.Contains("."))
        {
            return new RegisterResponseDto { Success = false, Message = "Định dạng Email không hợp lệ." };
        }

        if (string.IsNullOrWhiteSpace(request.Phone))
        {
            return new RegisterResponseDto { Success = false, Message = "Vui lòng nhập Số điện thoại (Phone)." };
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return new RegisterResponseDto { Success = false, Message = "Vui lòng nhập Mật khẩu (Password)." };
        }

        if (request.Password.Length < 6)
        {
            return new RegisterResponseDto { Success = false, Message = "Mật khẩu phải có ít nhất 6 ký tự." };
        }

        // 2. Kiểm tra mật khẩu xác nhận
        if (request.Password != request.ConfirmPassword)
        {
            return new RegisterResponseDto { Success = false, Message = "Mật khẩu xác nhận lần 2 không trùng khớp." };
        }

        // 3. Kiểm tra Email đã tồn tại hay chưa
        string cleanEmail = request.Email.Trim().ToLower();
        var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == cleanEmail);
        if (existingUser != null)
        {
            return new RegisterResponseDto { Success = false, Message = "Email này đã được đăng ký trên hệ thống." };
        }

        // 4. Tạo User mới - Cố định RoleId = 1 (Customer)
        var newUser = new User
        {
            RoleId = 1, // Role Customer
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim(),
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            Status = "active",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Users.AddAsync(newUser);
        await _unitOfWork.CompleteAsync();

        return new RegisterResponseDto
        {
            Success = true,
            Message = "Đăng ký tài khoản Khách Hàng (Customer) thành công!",
            User = new UserDto
            {
                UserId = newUser.UserId,
                RoleId = newUser.RoleId,
                RoleName = RoleNames.Customer,
                FullName = newUser.FullName,
                Email = newUser.Email,
                Phone = newUser.Phone,
                Address = newUser.Address,
                Status = newUser.Status
            }
        };
    }

    public async Task<UserDto?> GetUserByIdAsync(int userId)
    {
        var user = await _unitOfWork.Users.Query()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null) return null;

        return new UserDto
        {
            UserId = user.UserId,
            RoleId = user.RoleId,
            RoleName = user.Role.RoleName,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address,
            Status = user.Status
        };
    }

    public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string roleName)
    {
        var users = await _unitOfWork.Users.Query()
            .Include(u => u.Role)
            .Where(u => u.Role.RoleName == roleName)
            .ToListAsync();

        return users.Select(u => new UserDto
        {
            UserId = u.UserId,
            RoleId = u.RoleId,
            RoleName = u.Role.RoleName,
            FullName = u.FullName,
            Email = u.Email,
            Phone = u.Phone,
            Address = u.Address,
            Status = u.Status
        });
    }
}
