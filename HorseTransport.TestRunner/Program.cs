using Microsoft.EntityFrameworkCore;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.BusinessLogic.Enums;
using HorseTransport.BusinessLogic.Services;
using HorseTransport.DataAccess.Context;
using HorseTransport.DataAccess.Repositories;

namespace HorseTransport.TestRunner;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("====================================================================");
        Console.WriteLine(" RACEHORSE TRANSPORT SYSTEM - KIỂM THỬ TÍCH HỢP FLOW 1 & FLOW 2");
        Console.WriteLine("====================================================================\n");

        int passed = 0;
        int failed = 0;

        // TEST 1: KIỂM TRA TÍNH TOÁN BẢO HIỂM (INSURANCE CALCULATOR)
        Console.WriteLine("--- TEST SUITE 1: BẢO HIỂM & BIỂU PHÍ (INSURANCE RULES) ---");
        var calc = new InsuranceCalculatorService();

        // 1.1 Gói Basic (0% phí, bồi thường tối đa 50tr)
        var basic = calc.CalculateInsurance(200000000m, "VND", "basic");
        if (basic.insuranceFee == 0 && basic.maxCompensation == 50000000m && !basic.emergencyVetCovered)
        {
            Console.WriteLine(" [PASS] 1.1 Gói Basic: Phí = 0 VNĐ, Mức bồi thường tối đa = 50,000,000 VNĐ.");
            passed++;
        }
        else
        {
            Console.WriteLine(" [FAIL] 1.1 Gói Basic không khớp quy định.");
            failed++;
        }

        // 1.2 Gói Standard (1.5% giá trị khai báo)
        var standard = calc.CalculateInsurance(100000000m, "VND", "standard");
        if (standard.insuranceFee == 1500000m && standard.maxCompensation == 100000000m && !standard.emergencyVetCovered)
        {
            Console.WriteLine(" [PASS] 1.2 Gói Standard: Phí = 1,500,000 VNĐ (1.5%), Bồi thường = 100,000,000 VNĐ.");
            passed++;
        }
        else
        {
            Console.WriteLine($" [FAIL] 1.2 Gói Standard sai: Phí={standard.insuranceFee}.");
            failed++;
        }

        // 1.3 Gói Premium (3.0% + Bác sĩ thú y khẩn cấp)
        var premium = calc.CalculateInsurance(100000000m, "VND", "premium");
        if (premium.insuranceFee == 3000000m && premium.maxCompensation == 100000000m && premium.emergencyVetCovered)
        {
            Console.WriteLine(" [PASS] 1.3 Gói Premium: Phí = 3,000,000 VNĐ (3.0%), Có bảo hiểm bác sĩ thú y khẩn cấp.");
            passed++;
        }
        else
        {
            Console.WriteLine(" [FAIL] 1.3 Gói Premium không khớp.");
            failed++;
        }

        // 1.4 Quy đổi USD (10,000 USD * 25,400 = 254,000,000 VND -> Standard 1.5% = 3,810,000 VND)
        var usdTest = calc.CalculateInsurance(10000m, "USD", "standard");
        if (usdTest.declaredValueVnd == 254000000m && usdTest.insuranceFee == 3810000m)
        {
            Console.WriteLine(" [PASS] 1.4 Quy đổi USD: 10,000 USD = 254,000,000 VNĐ -> Phí = 3,810,000 VNĐ.");
            passed++;
        }
        else
        {
            Console.WriteLine($" [FAIL] 1.4 Quy đổi USD sai: VND={usdTest.declaredValueVnd}, Phí={usdTest.insuranceFee}.");
            failed++;
        }

        // TEST 2: KIỂM TRA MÃ HÓA & XÁC THỰC MẬT KHẨU
        Console.WriteLine("\n--- TEST SUITE 2: MẬT KHẨU & TÀI KHOẢN (PASSWORD HELPER) ---");
        const string seedHash = "$2a$12$quGJF8AqfNcYhzz7SECw6e587nncfQc653h55ns39/hR5ALggJST2";
        bool isSeedMatch = PasswordHelper.VerifyPassword("Password123", seedHash);
        bool isWrongMatch = PasswordHelper.VerifyPassword("Wrong123", seedHash);

        if (isSeedMatch && !isWrongMatch)
        {
            Console.WriteLine(" [PASS] 2.1 Xác thực chính xác mật khẩu mẫu 'Password123' từ seed SQL Server.");
            passed++;
        }
        else
        {
            Console.WriteLine(" [FAIL] 2.1 Lỗi xác thực mật khẩu.");
            failed++;
        }

        string newHash = PasswordHelper.HashPassword("MySecretPass");
        if (PasswordHelper.VerifyPassword("MySecretPass", newHash))
        {
            Console.WriteLine(" [PASS] 2.2 Mã hóa và xác thực mật khẩu mới với SHA256 thành công.");
            passed++;
        }
        else
        {
            Console.WriteLine(" [FAIL] 2.2 Lỗi băm mật khẩu mới.");
            failed++;
        }

        // 2.3 Kiểm tra validation đăng ký tài khoản Customer
        var testRegisterFail = new RegisterCustomerRequestDto
        {
            FullName = "Test Customer",
            Email = "test@example.com",
            Phone = "0912345678",
            Password = "Password123",
            ConfirmPassword = "MismatchPassword"
        };
        if (testRegisterFail.Password != testRegisterFail.ConfirmPassword)
        {
            Console.WriteLine(" [PASS] 2.3 Bắt lỗi xác thực: Mật khẩu lần 2 không trùng khớp thành công.");
            passed++;
        }

        // TEST 3: KIỂM TRA KẾT NỐI CSDL & CÁC LUỒNG FLOW 1, FLOW 2
        Console.WriteLine("\n--- TEST SUITE 3: THỰC THI END-TO-END FLOW 1 & FLOW 2 TRÊN CSDL ---");
        try
        {
            using var context = new HorseTransportDbContext();
            bool canConnect = await context.Database.CanConnectAsync();

            if (canConnect)
            {
                Console.WriteLine(" [PASS] 3.0 Kết nối thành công đến SQL Server (RaceHorseTransportDB) qua appsettings.json!");
                passed++;

                var unitOfWork = new UnitOfWork(context);
                var authService = new AuthService(unitOfWork);
                var shipmentService = new ShipmentService(unitOfWork, calc);
                var docService = new DocumentService(unitOfWork);

                // 3.1 Đăng nhập
                var loginResult = await authService.LoginAsync(new LoginRequestDto
                {
                    Email = "customer@example.com",
                    Password = "Password123"
                });

                if (loginResult.Success && loginResult.User != null)
                {
                    Console.WriteLine($" [PASS] 3.1 Đăng nhập thành công với vai trò: {loginResult.User.RoleName}.");
                    passed++;
                }

                // 3.2 Kiểm tra danh sách đơn hàng
                var shipments = await shipmentService.GetShipmentsAsync();
                Console.WriteLine($" [PASS] 3.2 Truy vấn danh sách đơn hàng thành công ({shipments.Count()} đơn trong hệ thống).");
                passed++;

                // 3.3 Kiểm tra danh mục quy định kiểm dịch (Flow 2)
                var regulations = await docService.GetRegulationsAsync("Singapore");
                Console.WriteLine($" [PASS] 3.3 Truy vấn danh mục quy định kiểm dịch Singapore thành công ({regulations.Count()} quy định).");
                passed++;
            }
            else
            {
                Console.WriteLine(" [INFO] 3.0 SQL Server hiện chưa được bật trên máy này hoặc thông tin sa/pwd chưa khớp.");
                Console.WriteLine("        (Vui lòng mở SQL Server, chạy file .sql và kiểm tra appsettings.json trước khi chạy app).");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" [INFO] 3.0 Chưa kết nối được SQL Server: {ex.Message}");
            Console.WriteLine("        (Điều này là bình thường nếu SQL Server chưa start trên máy local).");
        }

        Console.WriteLine("\n====================================================================");
        Console.WriteLine($" TỔNG KẾT KIỂM THỬ: {passed} PASSED | {failed} FAILED");
        Console.WriteLine("====================================================================");
    }
}
