using HorseTransport.BusinessLogic.Services;
using HorseTransport.DataAccess.Context;
using HorseTransport.DataAccess.Repositories;

namespace HorseTransport.WPFApp.Services;

public static class AppServices
{
    public static HorseTransportDbContext CreateDbContext() => new();
    public static IUnitOfWork CreateUnitOfWork() => new UnitOfWork(CreateDbContext());

    public static IAuthService GetAuthService()
    {
        return new AuthService(CreateUnitOfWork());
    }

    public static IHorseService GetHorseService()
    {
        return new HorseService(CreateUnitOfWork());
    }

    public static IInsuranceCalculatorService GetInsuranceCalculator()
    {
        return new InsuranceCalculatorService();
    }

    public static IShipmentService GetShipmentService()
    {
        return new ShipmentService(CreateUnitOfWork(), GetInsuranceCalculator());
    }

    public static IDocumentService GetDocumentService()
    {
        return new DocumentService(CreateUnitOfWork());
    }
}
