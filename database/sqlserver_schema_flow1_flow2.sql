-- ============================================================================
-- Hệ Thống Quản Lý Vận Chuyển Ngựa Đua Xuyên Quốc Gia (Horse Transport System)
-- Microsoft SQL Server 2019+ / Azure SQL
-- Phạm vi: Core + Flow 1 (Tạo & Duyệt Vận Chuyển) + Flow 2 (Hồ Sơ & Kiểm Dịch)
-- Phục vụ đồ án PRN212 (.NET 8, C#, WPF, Entity Framework Core)
-- ============================================================================

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = N'RaceHorseTransportDB')
BEGIN
    CREATE DATABASE [RaceHorseTransportDB] COLLATE Vietnamese_CI_AS;
END
GO

USE [RaceHorseTransportDB];
GO

-- ============================================================================
-- 1. DỌN DẸP BẢNG CŨ (NẾU ĐÃ TỒN TẠI) THEO THỨ TỰ RÀNG BUỘC KHÓA NGOẠI
-- ============================================================================
IF OBJECT_ID(N'dbo.DocumentApproval', N'U') IS NOT NULL DROP TABLE dbo.DocumentApproval;
IF OBJECT_ID(N'dbo.TransportDocument', N'U') IS NOT NULL DROP TABLE dbo.TransportDocument;
IF OBJECT_ID(N'dbo.Regulation', N'U') IS NOT NULL DROP TABLE dbo.Regulation;
IF OBJECT_ID(N'dbo.ShipmentBookingRevision', N'U') IS NOT NULL DROP TABLE dbo.ShipmentBookingRevision;
IF OBJECT_ID(N'dbo.ShipmentHorse', N'U') IS NOT NULL DROP TABLE dbo.ShipmentHorse;
IF OBJECT_ID(N'dbo.Shipment', N'U') IS NOT NULL DROP TABLE dbo.Shipment;
IF OBJECT_ID(N'dbo.Horse', N'U') IS NOT NULL DROP TABLE dbo.Horse;
IF OBJECT_ID(N'dbo.[User]', N'U') IS NOT NULL DROP TABLE dbo.[User];
IF OBJECT_ID(N'dbo.[Role]', N'U') IS NOT NULL DROP TABLE dbo.[Role];
GO

-- ============================================================================
-- 2. TẠO CÁC BẢNG DỮ LIỆU
-- ============================================================================

-- Bảng 1: Phân quyền hệ thống (Role)
CREATE TABLE dbo.[Role] (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255) NULL
);
GO

-- Bảng 2: Người dùng hệ thống (User)
CREATE TABLE dbo.[User] (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Address NVARCHAR(255) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT N'active' 
        CONSTRAINT CK_User_Status CHECK (Status IN (N'active', N'inactive', N'suspended')),
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_User_Role FOREIGN KEY (RoleId) REFERENCES dbo.[Role](RoleId)
);
GO

-- Bảng 3: Quản lý hồ sơ ngựa (Horse)
CREATE TABLE dbo.Horse (
    HorseId INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Breed NVARCHAR(100) NULL,
    Gender NVARCHAR(20) NOT NULL DEFAULT N'gelding' 
        CONSTRAINT CK_Horse_Gender CHECK (Gender IN (N'male', N'female', N'gelding')),
    DateOfBirth DATE NULL,
    Age INT NULL,
    MicrochipNo NVARCHAR(50) NULL UNIQUE,
    PassportNo NVARCHAR(50) NULL UNIQUE,
    Color NVARCHAR(100) NULL,
    Weight NVARCHAR(50) NULL,
    MedicalStatus NVARCHAR(255) NULL,
    SpecialRequirements NVARCHAR(MAX) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT N'active' 
        CONSTRAINT CK_Horse_Status CHECK (Status IN (N'active', N'in_transit', N'retired', N'deceased')),
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Horse_Owner FOREIGN KEY (OwnerId) REFERENCES dbo.[User](UserId)
);
GO

-- Bảng 4: Đơn vận chuyển (Shipment - Flow 1)
CREATE TABLE dbo.Shipment (
    ShipmentId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    RequestedBy INT NOT NULL,
    ApprovedBy INT NULL,
    ContactName NVARCHAR(150) NOT NULL,
    ContactPhone NVARCHAR(20) NOT NULL,
    ContactEmail NVARCHAR(150) NOT NULL,
    ContactAddress NVARCHAR(255) NULL,
    RequestedHorseCount INT NOT NULL DEFAULT 1,
    OriginLocation NVARCHAR(255) NOT NULL,
    DestinationLocation NVARCHAR(255) NOT NULL,
    TransportMode NVARCHAR(20) NOT NULL DEFAULT N'air' 
        CONSTRAINT CK_Shipment_TransportMode CHECK (TransportMode IN (N'road', N'air')),
    BookingType NVARCHAR(30) NOT NULL DEFAULT N'dedicated_charter' 
        CONSTRAINT CK_Shipment_BookingType CHECK (BookingType IN (N'dedicated_charter')),
    RequestedDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    DepartureDate DATETIME2 NULL,
    SpecialRequirements NVARCHAR(MAX) NULL,
    RejectionReason NVARCHAR(500) NULL,
    ChangeRequestNotes NVARCHAR(500) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT N'requested' 
        CONSTRAINT CK_Shipment_Status CHECK (Status IN (N'requested', N'change_requested', N'approved', N'rejected', N'cancelled')),
    StallUnitPrice DECIMAL(15,2) NULL,        -- Đơn giá mỗi chuồng (áp dụng cho Shared Stall)
    TransportCost DECIMAL(15,2) NULL,         -- Cước phí vận chuyển do Manager báo giá
    InsuranceFee DECIMAL(15,2) NOT NULL DEFAULT 0, -- Tổng phí bảo hiểm các ngựa
    TotalCost DECIMAL(15,2) NOT NULL DEFAULT 0,    -- TransportCost + InsuranceFee
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Shipment_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.[User](UserId),
    CONSTRAINT FK_Shipment_RequestedBy FOREIGN KEY (RequestedBy) REFERENCES dbo.[User](UserId),
    CONSTRAINT FK_Shipment_ApprovedBy FOREIGN KEY (ApprovedBy) REFERENCES dbo.[User](UserId)
);
CREATE NONCLUSTERED INDEX IX_Shipment_Status ON dbo.Shipment(Status);
CREATE NONCLUSTERED INDEX IX_Shipment_Customer ON dbo.Shipment(CustomerId);
GO

-- Bảng 5: Chi tiết ngựa trong chuyến vận chuyển & bảo hiểm (ShipmentHorse - Flow 1)
CREATE TABLE dbo.ShipmentHorse (
    ShipmentHorseId INT IDENTITY(1,1) PRIMARY KEY,
    ShipmentId INT NOT NULL,
    HorseId INT NOT NULL,
    StallNumber NVARCHAR(20) NULL,
    DeclaredValue DECIMAL(15,2) NOT NULL DEFAULT 0,
    DeclaredCurrency NVARCHAR(3) NOT NULL DEFAULT N'VND',
    ExchangeRate DECIMAL(18,6) NOT NULL DEFAULT 1.000000,
    DeclaredValueVnd DECIMAL(15,2) NOT NULL DEFAULT 0,
    InsurancePackage NVARCHAR(30) NOT NULL DEFAULT N'basic' 
        CONSTRAINT CK_ShipmentHorse_InsurancePackage CHECK (InsurancePackage IN (N'basic', N'standard', N'premium')),
    InsuranceFee DECIMAL(15,2) NOT NULL DEFAULT 0,
    MaxCompensation DECIMAL(15,2) NOT NULL DEFAULT 50000000,
    EmergencyVetCovered BIT NOT NULL DEFAULT 0,
    InsurancePolicyVersion NVARCHAR(30) NOT NULL DEFAULT N'equine-v1',
    Notes NVARCHAR(255) NULL,
    CONSTRAINT UQ_ShipmentHorse UNIQUE (ShipmentId, HorseId),
    CONSTRAINT FK_ShipmentHorse_Shipment FOREIGN KEY (ShipmentId) REFERENCES dbo.Shipment(ShipmentId) ON DELETE CASCADE,
    CONSTRAINT FK_ShipmentHorse_Horse FOREIGN KEY (HorseId) REFERENCES dbo.Horse(HorseId)
);
GO

-- Bảng 6: Lịch sử thay đổi loại booking sau khi Manager yêu cầu chỉnh sửa (ShipmentBookingRevision - Flow 1)
CREATE TABLE dbo.ShipmentBookingRevision (
    RevisionId INT IDENTITY(1,1) PRIMARY KEY,
    ShipmentId INT NOT NULL,
    ChangedBy INT NOT NULL,
    PreviousBookingType NVARCHAR(30) NOT NULL,
    BookingType NVARCHAR(30) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_BookingRevision_Shipment FOREIGN KEY (ShipmentId) REFERENCES dbo.Shipment(ShipmentId),
    CONSTRAINT FK_BookingRevision_User FOREIGN KEY (ChangedBy) REFERENCES dbo.[User](UserId)
);
GO

-- Bảng 7: Danh mục quy định kiểm dịch/hồ sơ pháp lý theo quốc gia (Regulation - Flow 2)
CREATE TABLE dbo.Regulation (
    RegulationId INT IDENTITY(1,1) PRIMARY KEY,
    Country NVARCHAR(100) NOT NULL,
    DocumentType NVARCHAR(100) NOT NULL, -- 'horse_passport', 'vaccination_certificate', 'health_certificate', 'import_permit'
    Description NVARCHAR(MAX) NULL,
    IsMandatory BIT NOT NULL DEFAULT 1,
    EffectiveDate DATE NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- Bảng 8: Hồ sơ tài liệu vận chuyển/kiểm dịch được nộp (TransportDocument - Flow 2)
CREATE TABLE dbo.TransportDocument (
    DocumentId INT IDENTITY(1,1) PRIMARY KEY,
    ShipmentId INT NULL,                      -- Gắn với chuyến đi cụ thể
    HorseId INT NOT NULL,                     -- Tài liệu thuộc về ngựa nào
    RegulationId INT NULL,                    -- Thuộc quy định nào (nếu có)
    UploadedBy INT NOT NULL,                  -- Người tải lên (Customer)
    DocType NVARCHAR(100) NOT NULL,           -- Loại giấy tờ
    DocNumber NVARCHAR(100) NULL,             -- Số hiệu giấy tờ/chứng chỉ
    FileUrl NVARCHAR(500) NOT NULL,           -- Đường dẫn lưu trữ file trên máy tính/server
    IssueDate DATE NULL,                      -- Ngày cấp
    ExpiryDate DATE NULL,                     -- Ngày hết hạn
    Status NVARCHAR(30) NOT NULL DEFAULT N'submitted' 
        CONSTRAINT CK_TransportDocument_Status CHECK (Status IN (N'draft', N'submitted', N'approved', N'rejected', N'expired')),
    ReviewerNotes NVARCHAR(500) NULL,         -- Ghi chú thẩm định từ Specialist
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Doc_Shipment FOREIGN KEY (ShipmentId) REFERENCES dbo.Shipment(ShipmentId),
    CONSTRAINT FK_Doc_Horse FOREIGN KEY (HorseId) REFERENCES dbo.Horse(HorseId),
    CONSTRAINT FK_Doc_Regulation FOREIGN KEY (RegulationId) REFERENCES dbo.Regulation(RegulationId),
    CONSTRAINT FK_Doc_Uploader FOREIGN KEY (UploadedBy) REFERENCES dbo.[User](UserId)
);
GO

-- Bảng 9: Tiến trình phê duyệt hồ sơ với cơ quan thẩm quyền (DocumentApproval - Flow 2)
CREATE TABLE dbo.DocumentApproval (
    ApprovalId INT IDENTITY(1,1) PRIMARY KEY,
    DocumentId INT NOT NULL,
    ApprovedBy INT NULL,                      -- Specialist xử lý
    AuthorityName NVARCHAR(150) NOT NULL,     -- Tên cơ quan (vd: Cục Thú y, Hải quan, AVS Singapore)
    Status NVARCHAR(30) NOT NULL DEFAULT N'pending' 
        CONSTRAINT CK_DocApproval_Status CHECK (Status IN (N'pending', N'approved', N'rejected')),
    ApprovalDate DATETIME2 NULL,
    Notes NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Approval_Document FOREIGN KEY (DocumentId) REFERENCES dbo.TransportDocument(DocumentId) ON DELETE CASCADE,
    CONSTRAINT FK_Approval_User FOREIGN KEY (ApprovedBy) REFERENCES dbo.[User](UserId)
);
GO

-- ============================================================================
-- 3. SEED DỮ LIỆU BAN ĐẦU (SEED DATA CHO DEV & TEST)
-- Mật khẩu mặc định cho tất cả tài khoản mẫu là: Password123
-- BCrypt Hash: $2a$12$quGJF8AqfNcYhzz7SECw6e587nncfQc653h55ns39/hR5ALggJST2
-- ============================================================================

-- Thêm Roles
SET IDENTITY_INSERT dbo.[Role] ON;
INSERT INTO dbo.[Role] (RoleId, RoleName, Description) VALUES
(1, N'Customer', N'Khách hàng - Chủ ngựa tạo yêu cầu và nộp hồ sơ'),
(2, N'Logistics Manager', N'Quản lý điều vận - Thẩm định và duyệt đơn vận chuyển'),
(3, N'Transport Specialist', N'Chuyên viên kiểm dịch - Thẩm định hồ sơ pháp lý và hải quan');
SET IDENTITY_INSERT dbo.[Role] OFF;
GO

-- Thêm Users mẫu (Tên người dùng sạch, không kèm hậu tố role)
SET IDENTITY_INSERT dbo.[User] ON;
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Email, Phone, PasswordHash, Address, Status) VALUES
(1, 1, N'Nguyễn Văn Chủ Ngựa', N'customer@example.com', N'0912345678', N'$2a$12$quGJF8AqfNcYhzz7SECw6e587nncfQc653h55ns39/hR5ALggJST2', N'Trang trại đua ngựa Củ Chi, TP.HCM', N'active'),
(2, 2, N'Trần Thị Quản Lý', N'manager@example.com', N'0987654321', N'$2a$12$quGJF8AqfNcYhzz7SECw6e587nncfQc653h55ns39/hR5ALggJST2', N'Văn phòng điều vận Tân Bình, TP.HCM', N'active'),
(3, 3, N'Lê Văn Thú Y', N'specialist@example.com', N'0909090909', N'$2a$12$quGJF8AqfNcYhzz7SECw6e587nncfQc653h55ns39/hR5ALggJST2', N'Trung tâm kiểm dịch động vật vùng VI', N'active');
SET IDENTITY_INSERT dbo.[User] OFF;
GO

-- Thêm Hồ sơ Ngựa mẫu cho Customer (UserId = 1)
SET IDENTITY_INSERT dbo.Horse ON;
INSERT INTO dbo.Horse (HorseId, OwnerId, Name, Breed, Gender, DateOfBirth, Age, MicrochipNo, PassportNo, Color, Weight, MedicalStatus, SpecialRequirements, Status) VALUES
(1, 1, N'Tia Chớp Đỏ (Red Flash)', N'Thoroughbred', N'male', '2020-03-15', 4, N'981098123456781', N'VN-RACE-00128', N'Hồng sắc (Chestnut)', N'480 kg', N'Sức khỏe tốt, đã tiêm đủ vaccine', N'Cần cỏ tươi giàu dinh dưỡng', N'active'),
(2, 1, N'Bạch Mã Hoàng Tử (Prince)', N'Arabian', N'gelding', '2021-05-20', 3, N'981098123456782', N'VN-RACE-00129', N'Bạch sắc (Grey)', N'450 kg', N'Thể trạng ổn định', N'Dễ bị giật mình khi bay', N'active'),
(3, 1, N'Hắc Báo (Black Panther)', N'Thoroughbred', N'female', '2019-11-10', 5, N'981098123456783', N'VN-RACE-00130', N'Hắc sắc (Black)', N'510 kg', N'Thể lực xuất sắc, không bệnh nền', N'Nhiệt độ chuồng duy trì 22-25 độ C', N'active');
SET IDENTITY_INSERT dbo.Horse OFF;
GO

-- Thêm Danh mục Quy định kiểm dịch mẫu (Regulation - Flow 2)
SET IDENTITY_INSERT dbo.Regulation ON;
INSERT INTO dbo.Regulation (RegulationId, Country, DocumentType, Description, IsMandatory, EffectiveDate) VALUES
(1, N'Singapore', N'horse_passport', N'Hộ chiếu ngựa quốc tế chính thức do Liên đoàn đua ngựa hoặc FEI cấp, có dán ảnh và xác thực vi mạch.', 1, '2026-01-01'),
(2, N'Singapore', N'vaccination_certificate', N'Chứng nhận tiêm phòng cúm ngựa (Equine Influenza) mũi nhắc lại trong vòng 6 tháng gần nhất.', 1, '2026-01-01'),
(3, N'Singapore', N'health_certificate', N'Giấy chứng nhận kiểm dịch động vật xuất khẩu do Cục Thú y cấp trước ngày xuất hành tối đa 72 giờ.', 1, '2026-01-01'),
(4, N'Singapore', N'import_permit', N'Giấy phép nhập khẩu do Cơ quan Thực phẩm và Thú y Singapore (AVS) cấp phê duyệt trước.', 1, '2026-01-01'),
(5, N'Malaysia', N'horse_passport', N'Hộ chiếu ngựa đua chính thức kèm bản khai lịch sử kiểm tra sức khỏe và chủ sở hữu.', 1, '2026-01-01'),
(6, N'Malaysia', N'vaccination_certificate', N'Chứng nhận tiêm chủng cúm và viêm não ngựa hợp lệ được chứng thực bởi cơ quan thú y quốc gia.', 1, '2026-01-01'),
(7, N'Malaysia', N'import_permit', N'Giấy phép nhập khẩu cấp bởi Cục Dịch vụ Thú y Malaysia (DVS).', 1, '2026-01-01'),
(8, N'Vietnam', N'health_certificate', N'Giấy chứng nhận kiểm dịch vận chuyển động vật nội tỉnh/liên tỉnh do Chi cục Thú y cấp.', 1, '2026-01-01');
SET IDENTITY_INSERT dbo.Regulation OFF;
GO

-- Thêm 1 đơn vận chuyển mẫu đang ở trạng thái 'requested' để test Flow 1
SET IDENTITY_INSERT dbo.Shipment ON;
INSERT INTO dbo.Shipment (
    ShipmentId, CustomerId, RequestedBy, ApprovedBy, ContactName, ContactPhone, ContactEmail, ContactAddress,
    RequestedHorseCount, OriginLocation, DestinationLocation, TransportMode, BookingType,
    RequestedDate, SpecialRequirements, Status, StallUnitPrice, TransportCost, InsuranceFee, TotalCost
) VALUES (
    1, 1, 1, NULL, N'Nguyễn Văn Chủ Ngựa', N'0912345678', N'customer@example.com', N'Trang trại đua ngựa Củ Chi, TP.HCM',
    2, N'Trang trại Củ Chi, TP.HCM, Việt Nam', N'Trường đua Singapore Turf Club, Singapore', N'air', N'dedicated_charter',
    SYSUTCDATETIME(), N'Cần kiểm tra nhiệt độ khoang máy bay liên tục trong chuyến bay', N'requested', NULL, NULL, 45000000, 45000000
);
SET IDENTITY_INSERT dbo.Shipment OFF;
GO

-- Gắn 2 con ngựa vào đơn vận chuyển trên kèm gói bảo hiểm (ShipmentHorse)
SET IDENTITY_INSERT dbo.ShipmentHorse ON;
INSERT INTO dbo.ShipmentHorse (
    ShipmentHorseId, ShipmentId, HorseId, StallNumber, DeclaredValue, DeclaredCurrency, ExchangeRate, DeclaredValueVnd,
    InsurancePackage, InsuranceFee, MaxCompensation, EmergencyVetCovered, InsurancePolicyVersion, Notes
) VALUES 
(1, 1, 1, N'STALL-A1', 1000000000.00, N'VND', 1.0, 1000000000.00, N'premium', 30000000.00, 1000000000.00, 1, N'equine-v1', N'Ngựa đua chủ lực'),
(2, 1, 2, N'STALL-A2', 500000000.00, N'VND', 1.0, 500000000.00, N'standard', 15000000.00, 500000000.00, 0, N'equine-v1', N'Ngựa đua dự bị');
SET IDENTITY_INSERT dbo.ShipmentHorse OFF;
GO

PRINT N'==============================================================';
PRINT N'Khởi tạo Cơ sở Dữ liệu RaceHorseTransportDB cho SQL Server thành công!';
PRINT N'Bao gồm các bảng: Role, User, Horse, Shipment, ShipmentHorse,';
PRINT N'ShipmentBookingRevision, Regulation, TransportDocument, DocumentApproval.';
PRINT N'Mật khẩu test mặc định cho tất cả user mẫu: Password123';
PRINT N'==============================================================';
GO
