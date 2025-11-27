-- ===========================================================================
-- DỮ LIỆU MẪU
-- ===========================================================================

SET NOCOUNT ON;

-- ===========================================================================
-- BƯỚC 1: CÁC BẢNG DANH MỤC HỆ THỐNG (LOOKUP TABLES)
-- ===========================================================================

INSERT INTO BookCondition (ConditionName) VALUES 
(N'Mới'),           -- ID: 1
(N'Tốt'),           -- ID: 2 (Hơi cũ nhưng còn tốt)
(N'Cũ'),            -- ID: 3 (Ngả màu, sờn gáy nhẹ)
(N'Hư hỏng nhẹ'),   -- ID: 4 (Rách vài trang, vẽ bậy)
(N'Rách nát/Hư nặng'),-- ID: 5 (Cần bảo trì hoặc bỏ)
(N'Mất');           -- ID: 6

INSERT INTO BookStatus (StatusName) VALUES 
(N'Sẵn sàng'),  -- ID: 1
(N'Đang mượn'), -- ID: 2
(N'Bảo trì'),   -- ID: 3 (Đang sửa chữa)
(N'Đã mất'),    -- ID: 4
(N'Thanh lý');  -- ID: 5 (Sách quá cũ loại khỏi kho)

INSERT INTO ReaderType (TypeName) VALUES 
(N'Sinh viên'),             -- ID: 1
(N'Học viên cao học'),      -- ID: 2
(N'Giảng viên'),            -- ID: 3
(N'Cán bộ công nhân viên'); -- ID: 4

INSERT INTO Role (RoleName) VALUES 
(N'Thủ thư'),        -- ID: 1 (Nhân viên mượn trả)
(N'Quản lý kho'),    -- ID: 2 (Nhập sách, kiểm kê)
(N'Admin hệ thống'); -- ID: 3 (Quản trị người dùng)

-- ===========================================================================
-- BƯỚC 2: CÁC BẢNG DANH MỤC NGHIỆP VỤ GỐC (UTC THEME)
-- ===========================================================================

-- Các khoa nòng cốt của ĐH GTVT
INSERT INTO Department (DepartmentName) VALUES
(N'Khoa Công trình'),           -- ID: 1
(N'Khoa Cơ khí'),              -- ID: 2
(N'Khoa Điện - Điện tử'),      -- ID: 3
(N'Khoa Công nghệ thông tin'), -- ID: 4
(N'Khoa Kinh tế vận tải'),     -- ID: 5
(N'Khoa Vận tải - Kinh tế'),   -- ID: 6
(N'Khoa Khoa học cơ bản'),     -- ID: 7
(N'Phòng Đào tạo');            -- ID: 8 (Cho khối CB-CNV)

-- Các NXB giáo trình kỹ thuật quen thuộc
INSERT INTO Publisher (PublisherName, Address) VALUES
(N'NXB Giao thông vận tải', N'80B Trần Hưng Đạo, Hoàn Kiếm, Hà Nội'), -- ID: 1
(N'NXB Xây dựng', N'37 Lê Đại Hành, Hai Bà Trưng, Hà Nội'),           -- ID: 2
(N'NXB Giáo dục Việt Nam', N'81 Trần Hưng Đạo, Hoàn Kiếm, Hà Nội'),   -- ID: 3
(N'NXB Khoa học và Kỹ thuật', N'70 Trần Hưng Đạo, Hoàn Kiếm, Hà Nội'),-- ID: 4
(N'NXB Trẻ', N'161B Lý Chính Thắng, Q.3, TP.HCM');                    -- ID: 5 (Cho sách tham khảo/văn học)

-- Tác giả (Kết hợp các cây đa cây đề trong ngành GTVT và tác giả hiện đại)
INSERT INTO Author (AuthorName, Note) VALUES
(N'GS.TS. Nguyễn Xuân Trục', N'Chuyên gia đầu ngành về Đường bộ'),            -- ID: 1
(N'PGS.TS. Phạm Duy Hữu', N'Chuyên gia về Cầu hầm'),                         -- ID: 2
(N'Nguyễn Đình Thám', N'Tác giả giáo trình Cơ kết cấu nổi tiếng'),           -- ID: 3
(N'Dương Cự Nhân', N'Tác giả giáo trình Sức bền vật liệu'),                  -- ID: 4
(N'Robert C. Martin', N'Tác giả sách CNTT kinh điển (Uncle Bob)'),           -- ID: 5
(N'Nhóm tác giả Bộ môn Đường sắt', N'Giáo trình nội bộ ĐH GTVT'),            -- ID: 6
(N'Nguyễn Nhật Ánh', N'Nhà văn (Sách giải trí)'),                            -- ID: 7
(N'TS. Trần Thị Kim Phượng', N'Giảng viên Khoa CNTT - ĐH GTVT');             -- ID: 8

-- Thể loại sách (Dùng mã nhập tay để dễ nhớ)
INSERT INTO Category (CategoryCode, CategoryName) VALUES
('GT-CT', N'Giáo trình - Công trình'),
('GT-CK', N'Giáo trình - Cơ khí'),
('GT-DD', N'Giáo trình - Điện/Điện tử'),
('GT-IT', N'Giáo trình - CNTT'),
('TK-KT', N'Sách tham khảo Kỹ thuật'),
('TK-XH', N'Sách tham khảo Xã hội/Kỹ năng'),
('VH', N'Văn học - Giải trí');

-- ===========================================================================
-- BƯỚC 3: CON NGƯỜI & TÀI KHOẢN
-- ===========================================================================

-- 3.1. Nhân viên thư viện
INSERT INTO Employee (FullName, Gender, DateOfBirth, Email, Telephone, RoleId, StartDate) VALUES
(N'Nguyễn Thị Thu Hương', 0, '1985-05-12', N'huongnt@utc.edu.vn', '0912345678', 1, '2015-09-01'), -- Thủ thư (NV00001)
(N'Trần Văn Minh', 1, '1990-08-20', N'minhtv@utc.edu.vn', '0987654321', 2, '2018-03-15'),       -- Quản lý kho (NV00002)
(N'Lê Hoàng Nam', 1, '1988-12-01', N'namlh@utc.edu.vn', '0909090909', 3, '2020-01-01');         -- Admin (NV00003)

-- 3.2. Độc giả (Sinh viên & Giảng viên UTC)
-- Lưu ý năm sinh phù hợp với thời điểm 2025
INSERT INTO Reader (FullName, Gender, DateOfBirth, NationalId, ReaderTypeId, DepartmentId, Email) VALUES
-- Sinh viên năm 3, 4 (sinh ~2003, 2004)
(N'Phạm Quang Huy', 1, '2004-03-15', '001204000001', 1, 1, N'huy.pq.22@st.utc.edu.vn'),  -- SV Công trình (DG00001)
(N'Nguyễn Lan Anh', 0, '2004-07-22', '001304000002', 1, 5, N'anh.nl.22@st.utc.edu.vn'),  -- SV Kinh tế VT (DG00002)
(N'Hoàng Tuấn Kiệt', 1, '2003-11-10', '001003000003', 1, 4, N'kiet.ht.21@st.utc.edu.vn'),-- SV CNTT năm 4 (DG00003)
(N'Vũ Thị Mai', 0, '2005-01-05', '001305000004', 1, 2, N'mai.vt.23@st.utc.edu.vn'),      -- SV Cơ khí năm 2 (DG00004)
-- Giảng viên
(N'TS. Trần Hữu Mạnh', 1, '1978-09-15', '001078000005', 3, 1, N'manhth@utc.edu.vn'),     -- GV Công trình (DG00005)
(N'ThS. Lê Ngọc Diệp', 0, '1985-04-20', '001385000006', 3, 4, N'diepln@utc.edu.vn');      -- GV CNTT (DG00006)

-- 3.3. Tài khoản hệ thống
-- Mật khẩu demo '123' (Thực tế cần hash)
-- Mật khẩu mặc định cho tất cả là '123'
-- Logic: Hash = SHA2_512('123' + Salt)

-- Tài khoản cho Thủ thư (NV01 - ID 1)
INSERT INTO Account (Username, PasswordHash, PasswordSalt, EmployeeId)
SELECT 
    'thu.huong', 
    HASHBYTES('SHA2_512', '123' + CAST(MySalt AS NVARCHAR(36))), 
    MySalt, 
    1
FROM (SELECT NEWID() AS MySalt) AS SaltGen;

-- Tài khoản cho Quản lý kho (NV02 - ID 2)
INSERT INTO Account (Username, PasswordHash, PasswordSalt, EmployeeId)
SELECT 
    'van.minh', 
    HASHBYTES('SHA2_512', '123' + CAST(MySalt AS NVARCHAR(36))), 
    MySalt, 
    2
FROM (SELECT NEWID() AS MySalt) AS SaltGen;

-- Tài khoản Admin (NV03 - ID 3) - Pass 'admin@123'
INSERT INTO Account (Username, PasswordHash, PasswordSalt, EmployeeId)
SELECT 
    'admin', 
    HASHBYTES('SHA2_512', 'admin@123' + CAST(MySalt AS NVARCHAR(36))), 
    MySalt, 
    3
FROM (SELECT NEWID() AS MySalt) AS SaltGen;

-- Tài khoản Sinh viên Huy (DG01 - ID 1)
INSERT INTO Account (Username, PasswordHash, PasswordSalt, ReaderId)
SELECT 
    'huy.pq.22', 
    HASHBYTES('SHA2_512', '123' + CAST(MySalt AS NVARCHAR(36))), 
    MySalt, 
    1
FROM (SELECT NEWID() AS MySalt) AS SaltGen;

-- Tài khoản Sinh viên Kiệt (DG03 - ID 3)
INSERT INTO Account (Username, PasswordHash, PasswordSalt, ReaderId)
SELECT 
    'kiet.ht.21', 
    HASHBYTES('SHA2_512', '123' + CAST(MySalt AS NVARCHAR(36))), 
    MySalt, 
    3
FROM (SELECT NEWID() AS MySalt) AS SaltGen;

-- Tài khoản Giảng viên Mạnh (DG05 - ID 5)
INSERT INTO Account (Username, PasswordHash, PasswordSalt, ReaderId)
SELECT 
    'manhth', 
    HASHBYTES('SHA2_512', '123' + CAST(MySalt AS NVARCHAR(36))), 
    MySalt, 
    5
FROM (SELECT NEWID() AS MySalt) AS SaltGen;

-- ===========================================================================
-- BƯỚC 4: CẤU TRÚC SÁCH (Đầu sách UTC & Bản sao)
-- ===========================================================================

-- 4.1. Đầu sách (BookTitle)
INSERT INTO BookTitle (Name, YearOfPublic, NumOfPage, Cost, CategoryId, PublisherId) VALUES
-- Sách chuyên ngành GTVT kinh điển
(N'Cơ học kết cấu (Tập 1)', 2020, 350, 85000, (SELECT CategoryId FROM Category WHERE CategoryCode='GT-CT'), 2),   -- ID: 1 (S00001)
(N'Cơ học kết cấu (Tập 2)', 2021, 380, 90000, (SELECT CategoryId FROM Category WHERE CategoryCode='GT-CT'), 2),   -- ID: 2 (S00002)
(N'Sức bền vật liệu', 2019, 450, 110000, (SELECT CategoryId FROM Category WHERE CategoryCode='GT-CK'), 3),       -- ID: 3 (S00003)
(N'Thiết kế đường ô tô (Tập 1)', 2022, 400, 120000, (SELECT CategoryId FROM Category WHERE CategoryCode='GT-CT'), 1), -- ID: 4 (S00004)
(N'Kinh tế vận tải và Logistics', 2023, 320, 95000, (SELECT CategoryId FROM Category WHERE CategoryCode='TK-KT'), 1), -- ID: 5 (S00005)
-- Sách CNTT
(N'Clean Code: A Handbook of Agile Software Craftsmanship', 2018, 464, 450000, (SELECT CategoryId FROM Category WHERE CategoryCode='TK-KT'), 4), -- ID: 6 (S00006 - Sách ngoại văn)
(N'Giáo trình Cấu trúc dữ liệu và Giải thuật', 2024, 300, 75000, (SELECT CategoryId FROM Category WHERE CategoryCode='GT-IT'), 3),               -- ID: 7 (S00007)
-- Sách giải trí
(N'Mắt Biếc', 2021, 280, 110000, (SELECT CategoryId FROM Category WHERE CategoryCode='VH'), 5);                                                   -- ID: 8 (S00008)

-- 4.2. Liên kết Sách - Tác giả
INSERT INTO BookTitleAuthor (BookTitleId, AuthorId) VALUES
(1, 3), -- Cơ kết cấu 1 - Nguyễn Đình Thám
(2, 3), -- Cơ kết cấu 2 - Nguyễn Đình Thám
(3, 4), -- Sức bền VL - Dương Cự Nhân
(4, 1), -- TK Đường - Nguyễn Xuân Trục
(6, 5), -- Clean Code - Robert C. Martin
(7, 8), -- GT Cấu trúc DL - Trần Thị Kim Phượng
(8, 7); -- Mắt Biếc - Nguyễn Nhật Ánh

-- 4.3. Bản sao sách vật lý (BookCopy)
-- QUAN TRỌNG: Khi mới nhập kho, tất cả đều là 'Sẵn sàng' (ID 1) và 'Mới' (ID 1).
-- Các trigger sẽ tự động đổi trạng thái khi có giao dịch mượn/trả.

-- Tạo số lượng lớn cho các giáo trình "hot" (VD: Cơ kết cấu, Sức bền)
DECLARE @i INT = 1;
WHILE @i <= 10 -- 10 cuốn Cơ kết cấu tập 1
BEGIN
    INSERT INTO BookCopy (Barcode, BookTitleId, Position, BookStatusId, BookConditionId, AcquiredDate)
    VALUES ('UTC-S01-C' + RIGHT('00' + CAST(@i AS VARCHAR(2)), 2), 1, N'Kệ A1-T1', 1, 1, '2025-01-15');
    SET @i = @i + 1;
END
-- (Các copy ID từ 1 đến 10)

SET @i = 1;
WHILE @i <= 10 -- 10 cuốn Sức bền vật liệu
BEGIN
    INSERT INTO BookCopy (Barcode, BookTitleId, Position, BookStatusId, BookConditionId, AcquiredDate)
    VALUES ('UTC-S03-C' + RIGHT('00' + CAST(@i AS VARCHAR(2)), 2), 3, N'Kệ A2-T3', 1, 1, '2025-02-20');
    SET @i = @i + 1;
END
-- (Các copy ID từ 11 đến 20)

-- Các sách khác số lượng ít hơn (3-5 cuốn)
INSERT INTO BookCopy (Barcode, BookTitleId, Position, BookStatusId, BookConditionId, AcquiredDate) VALUES
('UTC-S04-C01', 4, N'Kệ B1', 1, 1, '2025-08-10'), -- TK Đường (ID 21)
('UTC-S04-C02', 4, N'Kệ B1', 1, 1, '2025-08-10'), -- ID 22
('UTC-S04-C03', 4, N'Kệ B1', 1, 1, '2025-08-10'), -- ID 23
('UTC-S06-C01', 6, N'Kệ IT-Ref', 1, 1, '2025-09-05'), -- Clean Code (ID 24)
('UTC-S06-C02', 6, N'Kệ IT-Ref', 1, 1, '2025-09-05'), -- ID 25
('UTC-S07-C01', 7, N'Kệ IT-GT', 1, 1, '2025-09-01'), -- GT Cấu trúc DL (ID 26)
('UTC-S07-C02', 7, N'Kệ IT-GT', 1, 1, '2025-09-01'), -- ID 27
('UTC-S07-C03', 7, N'Kệ IT-GT', 1, 1, '2025-09-01'), -- ID 28
('UTC-S08-C01', 8, N'Kệ VH', 1, 1, '2025-10-01'),    -- Mắt Biếc (ID 29)
('UTC-S08-C02', 8, N'Kệ VH', 1, 1, '2025-10-01');    -- ID 30

-- ===========================================================================
-- BƯỚC 5: NGHIỆP VỤ MƯỢN TRẢ (KỊCH BẢN THỰC TẾ CUỐI NĂM 2025)
-- ===========================================================================

-- Lưu ý ID để tham chiếu:
-- NV01 (Hương - Thủ thư): EmployeeId = 1
-- DG01 (Huy - SV Công trình): ReaderId = 1
-- DG03 (Kiệt - SV CNTT): ReaderId = 3
-- DG05 (Mạnh - GV Công trình): ReaderId = 5

-- KỊCH BẢN 1: ĐÃ TRẢ XONG (Mượn đầu học kỳ tháng 9, trả tháng 10)
-- SV Huy mượn 2 cuốn giáo trình cơ bản.
INSERT INTO Loan (ReaderId, EmployeeId, LoanDate, Note) VALUES
(1, 1, '2025-09-15 09:30:00', N'Mượn giáo trình đầu kỳ 1 năm học 25-26'); -- LoanID 1

-- Chi tiết mượn (Sách Cơ kết cấu ID 1 và Sức bền ID 11) -> Trigger sẽ chuyển sang 'Đang mượn'
INSERT INTO LoanDetail (LoanId, CopyId, ExpiredDate, LoanConditionId) VALUES
(1, 1,  '2025-12-15', 1), -- Hạn 3 tháng (Giáo trình)
(1, 11, '2025-12-15', 1);

-- Ghi nhận trả (Trả sớm vào tháng 10, sách vẫn tốt) -> Trigger sẽ chuyển về 'Sẵn sàng'
UPDATE LoanDetail 
SET ActualReturnDate = '2025-10-20 14:00:00', ReturnConditionId = 2 -- Tốt
WHERE LoanId = 1;


-- KỊCH BẢN 2: ĐANG MƯỢN (Mới mượn tháng 11, chưa đến hạn)
-- SV Kiệt mượn sách tham khảo CNTT.
INSERT INTO Loan (ReaderId, EmployeeId, LoanDate) VALUES
(3, 1, '2025-11-05 10:00:00'); -- LoanID 2

-- Mượn cuốn Clean Code (ID 24) và GT Cấu trúc DL (ID 26). Hạn 2 tuần.
-- Sau lệnh này, sách ID 24 và 26 trong kho sẽ có trạng thái 'Đang mượn'.
INSERT INTO LoanDetail (LoanId, CopyId, ExpiredDate, LoanConditionId) VALUES
(2, 24, '2025-11-19', 1),
(2, 26, '2025-11-19', 1);


-- KỊCH BẢN 3: QUÁ HẠN (Mượn tháng 9, hạn tháng 10, giờ tháng 11 vẫn chưa trả)
-- GV Mạnh mượn sách tham khảo Thiết kế đường.
INSERT INTO Loan (ReaderId, EmployeeId, LoanDate, Note) VALUES
(5, 1, '2025-09-20 15:00:00', N'Giảng viên mượn tham khảo ngắn hạn'); -- LoanID 3

-- Mượn cuốn TK Đường (ID 21). Hạn 1 tháng (20/10).
-- Sau lệnh này, sách ID 21 sẽ 'Đang mượn'. Ứng dụng sẽ so sánh ExpiredDate với ngày hiện tại (giả sử 23/11/2025) để báo quá hạn.
INSERT INTO LoanDetail (LoanId, CopyId, ExpiredDate, LoanConditionId) VALUES
(3, 21, '2025-10-20', 1);


-- KỊCH BẢN 4: TRẢ SÁCH CÓ VẤN ĐỀ (Hư hỏng & Phạt tiền)
-- SV Huy (DG01) mượn tiếp 1 cuốn giải trí và 1 cuốn giáo trình khác vào cuối tháng 10.
INSERT INTO Loan (ReaderId, EmployeeId, LoanDate) VALUES
(1, 1, '2025-10-25 08:30:00'); -- LoanID 4

-- Mượn Mắt Biếc (ID 29) và Cơ kết cấu (ID 2)
INSERT INTO LoanDetail (LoanId, CopyId, ExpiredDate, LoanConditionId) VALUES
(4, 29, '2025-11-08', 1), -- Hạn 2 tuần
(4, 2,  '2026-01-25', 1); -- Hạn 3 tháng

-- Trả sách hôm nay (giả sử 23/11/2025):
-- Cuốn Mắt Biếc (ID 29) trả trễ hạn và bị rách bìa -> Phạt quá hạn + Phạt hư hỏng.
-- Cuốn Cơ kết cấu (ID 2) chưa trả.

-- Update trả cuốn ID 29: Tình trạng 'Hư hỏng nhẹ' (ID 4), Phạt 30k
-- Trigger thông minh sẽ chuyển trạng thái kho của cuốn 29 thành 'Bảo trì'.
UPDATE LoanDetail
SET ActualReturnDate = '2025-11-23 09:00:00', 
    ReturnConditionId = 4, -- Hư hỏng nhẹ
    FineAmount = 30000,    -- Tiền phạt thủ thư nhập
    Note = N'Trả quá hạn 15 ngày, sách bị rách bìa sau.'
WHERE LoanId = 4 AND CopyId = 29;

GO

-- ===========================================================================
-- KIỂM TRA KẾT QUẢ SAU KHI CHÈN
-- ===========================================================================

-- 1. Kiểm tra các mã tự sinh (Computed Columns)
SELECT TOP 3 EmployeeCode, FullName FROM Employee ORDER BY EmployeeId;
SELECT TOP 3 ReaderCode, FullName, ReaderType FROM V_ReaderDetails ORDER BY ReaderId;
SELECT TOP 3 BookCode, BookName FROM V_BookTitleDetails ORDER BY BookTitleId;

-- 2. Kiểm tra kho sách và trạng thái do Trigger cập nhật
-- Mong đợi:
-- Các cuốn Cơ kết cấu ID 3..10: Sẵn sàng
-- Cuốn Cơ kết cấu ID 1: Sẵn sàng (đã trả ở Kịch bản 1)
-- Cuốn Cơ kết cấu ID 2: Đang mượn (Kịch bản 4)
-- Các cuốn Clean Code, GT Cấu trúc DL (ID 24, 26): Đang mượn (Kịch bản 2)
-- Cuốn TK Đường (ID 21): Đang mượn (Kịch bản 3 - Quá hạn)
-- Cuốn Mắt Biếc (ID 29): Bảo trì (Kịch bản 4 - Trả hư hỏng)
SELECT CopyId, Barcode, BookTitleName, CurrentStatus, CurrentCondition 
FROM V_BookCopyInventory
WHERE CopyId IN (1, 2, 21, 24, 26, 29) -- Lọc vài cuốn tiêu biểu để kiểm tra
ORDER BY CopyId;

-- 3. Kiểm tra danh sách đang mượn (bao gồm quá hạn)
-- Giả sử ngày hiện tại là 23/11/2025 để tính quá hạn
DECLARE @CurrentDate DATE = '2025-11-23';

SELECT 
    L.LoanCode,
    R.ReaderCode,
    R.FullName AS ReaderName,
    BT.BookCode,
    BT.Name AS BookTitle,
    BC.Barcode,
    CONVERT(VARCHAR(10), LD.ExpiredDate, 103) AS ExpiredDateStr,
    CASE WHEN LD.ExpiredDate < @CurrentDate THEN N'QUÁ HẠN' ELSE N'Còn hạn' END AS Status
FROM LoanDetail LD
JOIN Loan L ON LD.LoanId = L.LoanId
JOIN Reader R ON L.ReaderId = R.ReaderId
JOIN BookCopy BC ON LD.CopyId = BC.CopyId
JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
WHERE LD.ActualReturnDate IS NULL -- Chỉ lấy sách chưa trả
ORDER BY LD.ExpiredDate;
