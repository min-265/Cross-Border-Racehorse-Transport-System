## Hệ Thống Quản Lý Vận Chuyển Ngựa Đua Xuyên Quốc Gia
### Công nghệ: C# .NET 8, WPF Desktop Application, Entity Framework Core, SQL Server

---

### 1. Cấu Trúc Solution .NET (3-Layer Pattern)

Solution: `HorseTransport.sln` gồm 4 Project:
*   **`HorseTransport.DataAccess`**: Quản lý Entity Framework Core DbContext (`HorseTransportDbContext`), 9 Entities, Generic Repository và Unit of Work.
*   **`HorseTransport.BusinessLogic`**: Tầng nghiệp vụ, DTOs, Enums, các Services:
    *   `AuthService`: Đăng nhập, phân quyền 3 roles (`Customer`, `Logistics Manager`, `Transport Specialist`).
    *   `HorseService`: Quản lý hồ sơ ngựa đua.
    *   `InsuranceCalculatorService`: Biểu phí bảo hiểm Basic, Standard, Premium, tỷ giá USD/VND.
    *   `ShipmentService`: **Flow 1** (Tạo đơn, báo giá cước, phê duyệt, từ chối, yêu cầu chỉnh sửa).
    *   `DocumentService`: **Flow 2** (Hồ sơ kiểm dịch, thẩm định giấy tờ, kiểm tra điều kiện khởi hành).
*   **`HorseTransport.WPFApp`**: Giao diện người dùng WPF (Desktop Application), quản lý `appsettings.json`, phân quyền tabs động theo Role.
*   **`HorseTransport.TestRunner`**: Console kiểm thử tự động toàn bộ logic Flow 1 & Flow 2.

---

### 2. Hướng Dẫn Thiết Lập Cơ Sở Dữ Liệu SQL Server

1. Mở **SQL Server Management Studio (SSMS)** hoặc **Azure Data Studio**.
2. Mở file script: `database/sqlserver_schema_flow1_flow2.sql`.
3. Bấm **Execute (F5)** để tạo CSDL `RaceHorseTransportDB` và nạp toàn bộ bảng cùng dữ liệu mẫu (Seed Data).

---

### 3. Cấu Hình Chuỗi Kết Nối trong `appsettings.json`

File cấu hình nằm tại: `HorseTransport.WPFApp/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=(local);uid=sa;pwd=12345;database=RaceHorseTransportDB;TrustServerCertificate=True;"
  }
}
```
*   Nếu SQL Server của bạn dùng tài khoản `sa` với mật khẩu khác, hãy sửa lại giá trị `pwd=...` trong file này.
*   Nếu dùng Windows Authentication: thay bằng `server=(local);database=RaceHorseTransportDB;Trusted_Connection=True;TrustServerCertificate=True;`.

---

### 4. Danh Sách Tài Khoản Mẫu Phục Vụ Đánh Giá / Chấm Điểm

| Vai Trò (Role) | Email | Mật Khẩu | Mục Đích |
| :--- | :--- | :--- | :--- |
| **Customer** | `customer@example.com` | `Password123` | Chủ ngựa tạo đơn vận chuyển & nộp chứng từ |
| **Logistics Manager** | `manager@example.com` | `Password123` | Quản lý điều vận, thẩm định và báo giá cước |
| **Transport Specialist** | `specialist@example.com` | `Password123` | Chuyên viên thẩm định hồ sơ & kiểm dịch |

*(Tại màn hình đăng nhập có sẵn 3 nút **Quick Login** để chuyển đổi vai trò nhanh chóng mà không cần gõ bàn phím).*

---

### 5. Kịch Bản Demo Hoàn Chỉnh Flow 1 & Flow 2

#### Kịch Bản Flow 1: Tạo và Phê Duyệt Yêu Cầu Vận Chuyển
1. **Khách hàng tạo đơn:**
   * Tại màn hình đăng nhập, bấm nút **"1. Khách Hàng (Customer)"**.
   * Chuyển sang Tab **"Tạo Yêu Cầu Vận Chuyển (Flow 1)"**.
   * Tích chọn 1 hoặc 2 con ngựa, nhập giá trị khai báo (ví dụ: `500,000,000 VND`), chọn gói bảo hiểm (`standard` hoặc `premium`).
   * Bấm **"Tính lại phí bảo hiểm"** để xem tổng phí bảo hiểm tạm tính.
   * Bấm **"GỬI YÊU CẦU VẬN CHUYỂN"**.
   * Đơn hàng sẽ được tạo với trạng thái `requested` và hiển thị trong Tab **"Đơn Vận Chuyển & Nộp Hồ Sơ Của Tôi"**.
2. **Quản lý điều vận phê duyệt và báo giá:**
   * Bấm nút **"Đăng xuất"** ở góc trên bên phải.
   * Bấm nút **"2. Quản Lý Điều Vận (Logistics Manager)"**.
   * Tại Tab **"Phê Duyệt & Báo Giá Đơn Vận Chuyển"**, chọn đơn hàng vừa tạo ở bảng bên trái.
   * Ở panel báo giá bên phải:
     * Nhập cước trọn gói chuyến đi bao chuyến (Flat Freight - ví dụ: `80,000,000`). Hệ thống sẽ tự động cộng dồn phí bảo hiểm và tính ra tổng chi phí.
   * Bấm **"PHÊ DUYỆT BÁO GIÁ (APPROVE)"**. Đơn hàng lập tức chuyển sang trạng thái `approved`.
   *(Quản lý cũng có thể bấm **"Yêu cầu sửa"** hoặc **"Từ chối đơn"** kèm lý do).*

---

#### Kịch Bản Flow 2: Quản Lý Hồ Sơ Pháp Lý & Kiểm Dịch Khởi Hành
1. **Khách hàng nộp chứng từ kiểm dịch:**
   * Đăng xuất và đăng nhập lại bằng **Customer**.
   * Vào Tab **"Đơn Vận Chuyển & Nộp Hồ Sơ Của Tôi"**, chọn đơn đã duyệt.
   * Bấm nút **"Nộp Hồ Sơ Kiểm Dịch (Flow 2)"**.
   * Chọn loại giấy tờ (ví dụ: Hộ chiếu ngựa, Tiêm phòng cúm, Kiểm dịch thú y, Giấy phép nhập khẩu), bấm **"Chọn tệp..."** để đính kèm file, chọn hạn dùng và bấm **"Tải lên & Nộp"**.
2. **Chuyên viên thẩm định hồ sơ:**
   * Đăng xuất và đăng nhập bằng **"3. Chuyên Viên Kiểm Dịch (Transport Specialist)"**.
   * Tại Tab **"Thẩm Định Hồ Sơ Kiểm Dịch"**, chọn hồ sơ vừa nộp.
   * Bấm **"Mở tệp chứng từ đính kèm"** để xem file.
   * Nhập ghi chú thẩm định, chọn hạn dùng và bấm **"Chấp Thuận"** (hoặc **"Từ Chối"**).
3. **Cổng kiểm tra điều kiện khởi hành (Compliance Gate):**
   * Chuyển sang Tab **"Kiểm Tra Điều Kiện Khởi Hành (Compliance Gate)"**.
   * Chọn chuyến đi đã duyệt và bấm **"KIỂM TRA ĐIỀU KIỆN KHỞI HÀNH"**.
   * Hệ thống sẽ tự động đối chiếu các quy định bắt buộc của nước đến (Singapore/Malaysia/Việt Nam) với toàn bộ hồ sơ của từng con ngựa:
     * Xuất hiện Banner **"ĐỦ ĐIỀU KIỆN KHỞI HÀNH (READY TO DEPART)"** màu xanh khi tất cả ngựa đã có đủ giấy tờ hợp lệ và còn hạn.
     * Hoặc xuất hiện Banner **"CHƯA ĐỦ ĐIỀU KIỆN KHỞI HÀNH (NOT READY TO DEPART)"** màu đỏ nếu còn ngựa thiếu giấy tờ hoặc giấy tờ đã hết hạn.

---

### 6. Chạy Kiểm Thử Tự Động (Console Test Runner)

Bạn có thể chạy kiểm thử tự động toàn bộ quy tắc nghiệp vụ bất kỳ lúc nào bằng lệnh:
```bash
dotnet run --project HorseTransport.TestRunner/HorseTransport.TestRunner.csproj
```
Kết quả kiểm thử tự động sẽ chạy qua 6 bộ test case kiểm tra biểu phí bảo hiểm, tỷ giá USD, xác thực mật khẩu băm, và kết nối CSDL.
