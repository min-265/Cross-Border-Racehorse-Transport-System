# Cross-Border Racehorse Transport Management System
## Đồ án môn học: PRN212 (.NET & C#)

Hệ thống quản lý vận chuyển ngựa đua xuyên quốc gia, tập trung vào 2 nghiệp vụ cốt lõi:
*   **Flow 1:** Tạo và Phê duyệt Yêu cầu Vận chuyển (Đặt chỗ Bao chuyến, biểu phí bảo hiểm Basic/Standard/Premium, báo giá cước vận chuyển).
*   **Flow 2:** Quản lý Hồ sơ Pháp lý & Kiểm dịch Thông quan (Hộ chiếu ngựa, tiêm phòng, kiểm dịch, giấy phép nhập khẩu, kiểm tra điều kiện khởi hành).

---

## 1. Công nghệ sử dụng

*   **Platform:** .NET 8.0 (LTS)
*   **Giao diện người dùng (Presentation):** WPF (Windows Presentation Foundation), XAML
*   **Kiến trúc:** 3-Layer Pattern kết hợp MVVM, Repository Pattern & Unit of Work
*   **Truy xuất CSDL (ORM):** Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer` v8.0.x)
*   **Hệ quản trị CSDL:** Microsoft SQL Server (`RaceHorseTransportDB`)
*   **Quản lý cấu hình:** `appsettings.json` (`Microsoft.Extensions.Configuration.Json`)

---

## 2. Cấu trúc Solution (`HorseTransport.sln`)

```text
PRN212_GROUP4/
│
├── HorseTransport.sln
│
├── HorseTransport.DataAccess/          # Tầng truy xuất dữ liệu (DAL)
│   ├── Context/HorseTransportDbContext.cs
│   ├── Entities/                       # 9 Entities (Role, User, Horse, Shipment, ...)
│   └── Repositories/                   # IRepository, Repository, IUnitOfWork, UnitOfWork
│
├── HorseTransport.BusinessLogic/       # Tầng nghiệp vụ (BLL)
│   ├── DTOs/                           # AuthDtos, HorseDtos, ShipmentDtos, DocumentDtos
│   ├── Enums/                          # Constants & Statuses
│   └── Services/                       # AuthService, HorseService, ShipmentService, DocumentService, InsuranceCalculatorService
│
├── HorseTransport.WPFApp/              # Tầng giao diện người dùng (Desktop App)
│   ├── appsettings.json                # Chuỗi kết nối SQL Server
│   ├── Converters/                     # CurrencyConverter, StatusColorConverter
│   ├── Session/UserSession.cs          # Quản lý phiên đăng nhập và phân quyền
│   └── Views/                          # LoginWindow, MainWindow, AddHorseDialog, UploadDocDialog, ReasonDialog
│
├── HorseTransport.TestRunner/          # Console test kiểm thử tự động toàn bộ logic
│
├── database/                           # Script SQL Server
│   └── sqlserver_schema_flow1_flow2.sql # Script tạo CSDL RaceHorseTransportDB và Seed Data
│
└── docs/                               # Tài liệu dự án
    └── PRN212_RUN_GUIDE.md             # Hướng dẫn chi tiết cách chạy và kịch bản demo
```

---

## 3. Khởi chạy ứng dụng

1. **Thiết lập CSDL:** Mở SQL Server Management Studio (SSMS), mở và chạy file `database/sqlserver_schema_flow1_flow2.sql`.
2. **Kiểm tra kết nối:** Kiểm tra chuỗi kết nối trong `HorseTransport.WPFApp/appsettings.json` (sửa lại mật khẩu `pwd` nếu cần).
3. **Chạy ứng dụng:** Mở `HorseTransport.sln` bằng Visual Studio, chọn `HorseTransport.WPFApp` làm Startup Project và nhấn **F5**.
4. **Tài khoản đăng nhập mẫu:**
   *   Customer: `customer@example.com` / `Password123`
   *   Logistics Manager: `manager@example.com` / `Password123`
   *   Transport Specialist: `specialist@example.com` / `Password123`
   *(Có sẵn 3 nút Quick Login tại màn hình đăng nhập).*
