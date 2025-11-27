/*
===========================================================================
Mô tả: CSDL tối ưu cho ứng dụng WinForms/Web, bao gồm:
       - Quản lý theo đầu sách và bản sao vật lý (Book Copies)
       - Tự động sinh mã hiển thị (Computed Columns)
       - Trigger nghiệp vụ chặn mượn trùng và cập nhật kho
       - Views làm phẳng dữ liệu
       - Indexes tối ưu tìm kiếm
       - Stored Procedure xử lý giao dịch mượn sách
===========================================================================
*/

USE [master];
GO

-- 1. KHỞI TẠO DATABASE
-- Kiểm tra và xóa DB cũ nếu tồn tại để đảm bảo môi trường sạch
IF DB_ID('LibraryDB') IS NOT NULL
BEGIN
    ALTER DATABASE [LibraryDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [LibraryDB];
END
GO

CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO

-- =========================================================
-- PHẦN 2: TẠO CÁC KIỂU DỮ LIỆU NGƯỜI DÙNG (USER-DEFINED TYPES)
-- Cần tạo trước để dùng trong Stored Procedure sau này
-- =========================================================

-- Kiểu bảng để truyền danh sách sách muốn mượn từ ứng dụng xuống
CREATE TYPE udt_LoanItems AS TABLE (
    CopyId INT,           -- ID bản sao sách muốn mượn
    ExpiredDate DATETIME, -- Hạn trả cho cuốn này
    LoanConditionId INT   -- Tình trạng lúc mượn
);
GO

-- =========================================================
-- PHẦN 3: CÁC BẢNG DANH MỤC HỆ THỐNG (LOOKUP TABLES)
-- =========================================================

CREATE TABLE BookCondition (
    ConditionId INT IDENTITY(1,1) PRIMARY KEY,
    ConditionName NVARCHAR(50) NOT NULL UNIQUE -- VD: Mới, Tốt, Cũ, Rách, Mất
);

CREATE TABLE BookStatus (
    StatusId INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE -- VD: Sẵn sàng, Đang mượn, Bảo trì, Đã mất
);

CREATE TABLE ReaderType (
    ReaderTypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL UNIQUE -- VD: Sinh viên, Giảng viên
);

CREATE TABLE Role (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE -- VD: Thủ thư, Admin
);

-- =========================================================
-- PHẦN 4: CÁC BẢNG DANH MỤC NGHIỆP VỤ CƠ BẢN
-- =========================================================

CREATE TABLE Department (
    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL
);

CREATE TABLE Publisher (
    PublisherId INT IDENTITY(1,1) PRIMARY KEY,
    PublisherName NVARCHAR(200) NOT NULL,
    Address NVARCHAR(200),
    Email NVARCHAR(100)
);

CREATE TABLE Author (
    AuthorId INT IDENTITY(1,1) PRIMARY KEY,
    AuthorName NVARCHAR(200) NOT NULL,
    Website NVARCHAR(100),
    Note NVARCHAR(MAX)
);

CREATE TABLE Category (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryCode VARCHAR(20) UNIQUE NOT NULL, -- Mã nhập tay để phân loại (VD: IT, VH)
    CategoryName NVARCHAR(100) NOT NULL
);

-- =========================================================
-- PHẦN 5: CON NGƯỜI & TÀI KHOẢN (Sử dụng Computed Column cho Mã)
-- =========================================================

CREATE TABLE Employee (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    -- Tự động sinh mã NV00001, NV00002...
    EmployeeCode AS ('NV' + RIGHT('00000' + CAST(EmployeeId AS VARCHAR(5)), 5)) PERSISTED UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Gender BIT, -- 0: Nữ, 1: Nam
    DateOfBirth DATE,
    Email NVARCHAR(100),
    Telephone VARCHAR(15),
    RoleId INT,
    StartDate DATE DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RoleId) REFERENCES Role(RoleId)
);

CREATE TABLE Reader (
    ReaderId INT IDENTITY(1,1) PRIMARY KEY,
    -- Tự động sinh mã DG00001, DG00002...
    ReaderCode AS ('DG' + RIGHT('00000' + CAST(ReaderId AS VARCHAR(5)), 5)) PERSISTED UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Gender BIT,
    DateOfBirth DATE,
    NationalId VARCHAR(20),
    ReaderTypeId INT,
    Email NVARCHAR(100),
    Telephone VARCHAR(15),
    Address NVARCHAR(200),
    DepartmentId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (DepartmentId) REFERENCES Department(DepartmentId),
    FOREIGN KEY (ReaderTypeId) REFERENCES ReaderType(ReaderTypeId)
);

-- 7. TÀI KHOẢN HỆ THỐNG
CREATE TABLE Account (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    
    -- BẢO MẬT: Không lưu Password Plain text. Lưu Hash và Salt.
    -- SHA2_512 trả về 64 bytes.
    PasswordHash BINARY(64) NOT NULL, 
    -- Dùng GUID làm Salt (Muối) để chống Rainbow Table attack
    PasswordSalt UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(), 
    
    EmployeeId INT NULL,
    ReaderId INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId),
    FOREIGN KEY (ReaderId) REFERENCES Reader(ReaderId)
);

-- Filtered Index
CREATE UNIQUE INDEX UQ_Account_Reader_Filtered ON Account(ReaderId) WHERE ReaderId IS NOT NULL;
CREATE UNIQUE INDEX UQ_Account_Employee_Filtered ON Account(EmployeeId) WHERE EmployeeId IS NOT NULL;

-- Tài khoản phải liên kết với ít nhất 1 người
ALTER TABLE Account ADD CONSTRAINT CK_Account_MustLinkPerson 
CHECK (EmployeeId IS NOT NULL OR ReaderId IS NOT NULL);

-- =========================================================
-- PHẦN 6: CẤU TRÚC SÁCH (Đầu sách & Bản sao vật lý)
-- =========================================================

-- Đầu sách (Thông tin chung)
CREATE TABLE BookTitle (
    BookTitleId INT IDENTITY(1,1) PRIMARY KEY,
    -- Tự động sinh mã S00001, S00002...
    BookCode AS ('S' + RIGHT('00000' + CAST(BookTitleId AS VARCHAR(5)), 5)) PERSISTED UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    YearOfPublic INT,
    NumOfPage INT,
    Cost DECIMAL(10,2),
    CategoryId INT,
    PublisherId INT,
    ImageURL NVARCHAR(MAX),
    FOREIGN KEY (CategoryId) REFERENCES Category(CategoryId),
    FOREIGN KEY (PublisherId) REFERENCES Publisher(PublisherId)
);

-- Bảng trung gian Sách - Tác giả (Quan hệ N-N)
CREATE TABLE BookTitleAuthor (
    BookTitleId INT,
    AuthorId INT,
    PRIMARY KEY (BookTitleId, AuthorId),
    FOREIGN KEY (BookTitleId) REFERENCES BookTitle(BookTitleId),
    FOREIGN KEY (AuthorId) REFERENCES Author(AuthorId)
);

-- Bản sao sách vật lý (Quản lý từng cuốn trên kệ)
CREATE TABLE BookCopy (
    CopyId INT IDENTITY(1,1) PRIMARY KEY,
    Barcode VARCHAR(50) UNIQUE NOT NULL, -- Mã vạch thực tế dán trên sách (để quét)
    BookTitleId INT NOT NULL,
    Position NVARCHAR(50), -- Vị trí kệ
    BookStatusId INT NOT NULL, -- Trạng thái kho (Sẵn sàng, Đang mượn...)
    BookConditionId INT NOT NULL, -- Tình trạng vật lý (Mới, Cũ...)
    AcquiredDate DATE DEFAULT GETDATE(),
    FOREIGN KEY (BookTitleId) REFERENCES BookTitle(BookTitleId),
    FOREIGN KEY (BookStatusId) REFERENCES BookStatus(StatusId),
    FOREIGN KEY (BookConditionId) REFERENCES BookCondition(ConditionId)
);

-- =========================================================
-- PHẦN 7: NGHIỆP VỤ MƯỢN TRẢ
-- =========================================================

-- Header phiếu mượn
CREATE TABLE Loan (
    LoanId INT IDENTITY(1,1) PRIMARY KEY,
    -- Tự động sinh mã phiếu PM00001...
    LoanCode AS ('PM' + RIGHT('00000' + CAST(LoanId AS VARCHAR(5)), 5)) PERSISTED UNIQUE,
    ReaderId INT NOT NULL,
    EmployeeId INT NOT NULL,
    LoanDate DATETIME DEFAULT GETDATE(),
    Note NVARCHAR(MAX),
    FOREIGN KEY (ReaderId) REFERENCES Reader(ReaderId),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);

-- Chi tiết mượn (Từng cuốn sách trong phiếu)
CREATE TABLE LoanDetail (
    LoanDetailId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT NOT NULL,
    CopyId INT NOT NULL, -- Tham chiếu đến bản sao vật lý
    ExpiredDate DATETIME NOT NULL, -- Hạn trả riêng từng cuốn
    LoanConditionId INT NOT NULL, -- Tình trạng khi mượn
    ReturnConditionId INT NULL, -- Tình trạng khi trả (NULL nếu chưa trả)
    ActualReturnDate DATETIME NULL, -- Ngày trả thực tế (NULL nếu chưa trả)
    FineAmount DECIMAL(10,2) DEFAULT 0, -- Tiền phạt cho cuốn này
    Note NVARCHAR(MAX),
    FOREIGN KEY (LoanId) REFERENCES Loan(LoanId),
    FOREIGN KEY (CopyId) REFERENCES BookCopy(CopyId),
    FOREIGN KEY (LoanConditionId) REFERENCES BookCondition(ConditionId),
    FOREIGN KEY (ReturnConditionId) REFERENCES BookCondition(ConditionId)
);
GO

-- =========================================================
-- PHẦN 8: TRIGGERS NGHIỆP VỤ
-- =========================================================

-- Trigger 1: Xử lý khi MƯỢN SÁCH (Chặn Double Booking & Cập nhật kho)
CREATE TRIGGER trg_LoanDetail_Insert_CheckAndSet
ON LoanDetail
AFTER INSERT -- Dùng AFTER nhưng Rollback trong cùng transaction vẫn an toàn
AS
BEGIN
    SET NOCOUNT ON;
    
    -- A. KIỂM TRA ĐIỀU KIỆN (Chặn Double Booking)
    -- Tìm xem có cuốn sách nào vừa được insert mà trạng thái trong kho KHÔNG PHẢI LÀ 'Sẵn sàng' không
    -- Lưu ý: Cần đảm bảo 'Sẵn sàng' là trạng thái cho phép mượn duy nhất.
    IF EXISTS (
        SELECT 1
        FROM Inserted i
        JOIN BookCopy bc ON i.CopyId = bc.CopyId
        JOIN BookStatus bs ON bc.BookStatusId = bs.StatusId
        WHERE bs.StatusName != N'Sẵn sàng'
    )
    BEGIN
        -- Nếu có, hủy giao dịch và báo lỗi
        RAISERROR (N'Lỗi nghiệp vụ: Một trong các cuốn sách được chọn không ở trạng thái Sẵn sàng để cho mượn.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- B. NẾU HỢP LỆ, CẬP NHẬT TRẠNG THÁI KHO
    -- Tìm ID của trạng thái 'Đang mượn'
    DECLARE @DangMuonStatusId INT = (SELECT StatusId FROM BookStatus WHERE StatusName = N'Đang mượn');

    UPDATE Bc
    SET Bc.BookStatusId = @DangMuonStatusId
    FROM BookCopy Bc
    INNER JOIN inserted i ON Bc.CopyId = i.CopyId;
END;
GO

-- Trigger 2: Xử lý khi TRẢ SÁCH (Logic thông minh dựa trên tình trạng trả)
CREATE TRIGGER trg_LoanDetail_Update_SmartReturn
ON LoanDetail
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Chỉ xử lý khi cột ActualReturnDate được cập nhật (có nghĩa là sách được trả)
    IF UPDATE(ActualReturnDate)
    BEGIN
        -- Lấy các ID trạng thái kho cần thiết
        DECLARE @SanSangId INT = (SELECT StatusId FROM BookStatus WHERE StatusName = N'Sẵn sàng');
        DECLARE @BaoTriId INT = (SELECT StatusId FROM BookStatus WHERE StatusName = N'Bảo trì');
        DECLARE @DaMatId INT = (SELECT StatusId FROM BookStatus WHERE StatusName = N'Đã mất');

        -- Cập nhật BookCopy dựa trên Tên của tình trạng trả vật lý (ReturnConditionName)
        UPDATE Bc
        SET 
            Bc.BookConditionId = i.ReturnConditionId, -- Cập nhật tình trạng vật lý mới
            -- Logic thông minh để set trạng thái kho
            Bc.BookStatusId = CASE 
                                WHEN Cond.ConditionName = N'Mất' THEN @DaMatId
                                WHEN Cond.ConditionName IN (N'Rách nát', N'Hư hỏng nặng') THEN @BaoTriId
                                ELSE @SanSangId -- Các trường hợp còn lại (Mới, Tốt, Cũ nhẹ...) thì Sẵn sàng
                              END
        FROM BookCopy Bc
        INNER JOIN inserted i ON Bc.CopyId = i.CopyId
        INNER JOIN deleted d ON i.LoanDetailId = d.LoanDetailId
        -- Join để lấy tên tình trạng trả vật lý
        INNER JOIN BookCondition Cond ON i.ReturnConditionId = Cond.ConditionId
        WHERE d.ActualReturnDate IS NULL AND i.ActualReturnDate IS NOT NULL;
    END
END;
GO

-- =========================================================
-- PHẦN 9: INDEXES (Tối ưu hiệu năng tìm kiếm)
-- =========================================================

-- Tìm kiếm Sách và Tác giả
CREATE INDEX IX_BookTitle_Name ON BookTitle(Name);
CREATE INDEX IX_Author_AuthorName ON Author(AuthorName);

-- Tìm kiếm Độc giả
CREATE INDEX IX_Reader_FullName ON Reader(FullName);
CREATE INDEX IX_Reader_NationalId ON Reader(NationalId);

-- Tìm kiếm Nhân viên
CREATE INDEX IX_Employee_FullName ON Employee(FullName);
GO

-- Các cột mã hiển thị (BookCode, ReaderCode...) đã là UNIQUE nên tự động có Index.

-- =========================================================
-- PHẦN 10: VIEWS (Làm phẳng dữ liệu cho ứng dụng)
-- =========================================================

-- View 1: Thông tin chi tiết Đầu sách

CREATE OR ALTER VIEW V_BookTitleDetails AS
SELECT 
    BT.BookTitleId, BT.BookCode, BT.Name AS BookName, BT.YearOfPublic, BT.NumOfPage,
    BT.Cost, BT.ImageURL, C.CategoryName, P.PublisherName
FROM BookTitle BT
LEFT JOIN Category C ON BT.CategoryId = C.CategoryId
LEFT JOIN Publisher P ON BT.PublisherId = P.PublisherId;
GO

-- View 2: Tổng hợp kho sách (Quan trọng nhất để quản lý)
CREATE OR ALTER VIEW V_BookCopyInventory AS
SELECT 
    BC.CopyId, BC.Barcode, BT.BookCode, BT.Name AS BookTitleName, C.CategoryName,
    BC.Position, BS.StatusName AS CurrentStatus, BCond.ConditionName AS CurrentCondition, BC.AcquiredDate
FROM BookCopy BC
INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
LEFT JOIN Category C ON BT.CategoryId = C.CategoryId
INNER JOIN BookStatus BS ON BC.BookStatusId = BS.StatusId
INNER JOIN BookCondition BCond ON BC.BookConditionId = BCond.ConditionId;
GO

-- View 3: Thông tin chi tiết Độc giả
CREATE OR ALTER VIEW V_ReaderDetails AS
SELECT 
    R.ReaderId, R.ReaderCode, R.FullName,
    CASE WHEN R.Gender = 1 THEN N'Nam' ELSE N'Nữ' END AS GenderText,
    R.DateOfBirth, R.NationalId, RT.TypeName AS ReaderType, D.DepartmentName,
    R.Email, R.Telephone, R.IsActive
FROM Reader R
LEFT JOIN Department D ON R.DepartmentId = D.DepartmentId
LEFT JOIN ReaderType RT ON R.ReaderTypeId = RT.ReaderTypeId;
GO

-- =========================================================
-- PHẦN 11: STORED PROCEDURES (Nghiệp vụ giao dịch)
-- =========================================================

-- Procedure Mượn sách (Sử dụng Transaction và Table-Valued Parameter)
CREATE OR ALTER PROCEDURE sp_BorrowBooksTransaction
    @ReaderId INT,
    @EmployeeId INT,
    @Note NVARCHAR(MAX) = NULL,
    @LoanItemsList udt_LoanItems READONLY -- Nhận danh sách sách từ C#
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON; -- Tự động rollback khi có lỗi nghiêm trọng

    BEGIN TRY
        BEGIN TRANSACTION; -- Bắt đầu giao dịch

        -- 1. Tạo Phiếu mượn (Header)
        INSERT INTO Loan (ReaderId, EmployeeId, Note)
        VALUES (@ReaderId, @EmployeeId, @Note);

        -- Lấy ID của phiếu vừa tạo
        DECLARE @NewLoanId INT = SCOPE_IDENTITY();

        -- 2. Tạo Chi tiết mượn (Details)
        -- Trigger 'trg_LoanDetail_Insert_CheckAndSet' sẽ chạy tại đây để kiểm tra và cập nhật kho.
        INSERT INTO LoanDetail (LoanId, CopyId, ExpiredDate, LoanConditionId)
        SELECT @NewLoanId, CopyId, ExpiredDate, LoanConditionId
        FROM @LoanItemsList;

        COMMIT TRANSACTION; -- Lưu tất cả nếu thành công
        
        -- Trả về kết quả cho ứng dụng
        SELECT @NewLoanId AS NewLoanId, N'Mượn sách thành công!' AS Message;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; -- Hủy giao dịch nếu có lỗi

        -- Ném lỗi ra ngoài cho ứng dụng bắt
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH;
END;
GO
