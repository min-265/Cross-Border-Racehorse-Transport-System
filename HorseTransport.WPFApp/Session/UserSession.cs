using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.BusinessLogic.Enums;

namespace HorseTransport.WPFApp.Session;

public static class UserSession
{
    public static UserDto? CurrentUser { get; set; }

    public static bool IsLoggedIn => CurrentUser != null;
    public static bool IsCustomer => CurrentUser?.RoleName == RoleNames.Customer;
    public static bool IsManager => CurrentUser?.RoleName == RoleNames.LogisticsManager;
    public static bool IsSpecialist => CurrentUser?.RoleName == RoleNames.TransportSpecialist;

    public static void Logout()
    {
        CurrentUser = null;
    }
}
