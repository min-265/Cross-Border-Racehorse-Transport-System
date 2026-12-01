using HorseTransport.BusinessLogic.DTOs;

namespace HorseTransport.BusinessLogic.Services;

public interface IInsuranceCalculatorService
{
    (decimal declaredValueVnd, decimal insuranceFee, decimal maxCompensation, bool emergencyVetCovered) 
        CalculateInsurance(decimal declaredValue, string currency, string package);
}

public class InsuranceCalculatorService : IInsuranceCalculatorService
{
    private const decimal UsdExchangeRate = 25400m; // Tỷ giá quy đổi mặc định USD sang VND

    public (decimal declaredValueVnd, decimal insuranceFee, decimal maxCompensation, bool emergencyVetCovered) 
        CalculateInsurance(decimal declaredValue, string currency, string package)
    {
        currency = (currency ?? "VND").Trim().ToUpper();
        package = (package ?? "basic").Trim().ToLower();

        // 1. Tính giá trị quy đổi sang VND
        decimal declaredValueVnd;
        if (currency == "USD")
        {
            declaredValueVnd = Math.Round(declaredValue * UsdExchangeRate, 2, MidpointRounding.AwayFromZero);
        }
        else
        {
            declaredValueVnd = Math.Round(declaredValue, 2, MidpointRounding.AwayFromZero);
        }

        // 2. Tính phí bảo hiểm & quyền lợi theo gói
        decimal insuranceFee = 0;
        decimal maxCompensation = 50000000m; // 50 triệu mặc định cho basic
        bool emergencyVetCovered = false;

        switch (package)
        {
            case "standard":
                // 1.5% giá trị khai báo
                insuranceFee = Math.Round(declaredValueVnd * 0.015m, 0, MidpointRounding.AwayFromZero);
                maxCompensation = declaredValueVnd;
                emergencyVetCovered = false;
                break;

            case "premium":
                // 3.0% giá trị khai báo
                insuranceFee = Math.Round(declaredValueVnd * 0.030m, 0, MidpointRounding.AwayFromZero);
                maxCompensation = declaredValueVnd;
                emergencyVetCovered = true;
                break;

            case "basic":
            default:
                // Phí 0 VND, bảo hiểm cơ bản tối đa 50 triệu
                insuranceFee = 0;
                maxCompensation = 50000000m;
                emergencyVetCovered = false;
                break;
        }

        return (declaredValueVnd, insuranceFee, maxCompensation, emergencyVetCovered);
    }
}
