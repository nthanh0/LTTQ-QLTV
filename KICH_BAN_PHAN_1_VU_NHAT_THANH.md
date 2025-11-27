# KỊCH BẢN PHẦN 1 - VŨ NHẬT THANH
## Thiết kế CSDL, Kiến trúc Hệ thống & Bảo mật
### Thời lượng: 6-7 phút

---

## GIỚI THIỆU NGƯỜI THUYẾT TRÌNH

**Họ và tên:** Vũ Nhật Thanh  
**Vai trò:** Thiết kế CSDL, tinh chỉnh GUI, căn chỉnh giao diện  
**Phần trình bày:** Tổng quan hệ thống, Kiến trúc, Kỹ thuật CSDL nâng cao, Bảo mật

---

## PHẦN 1.1: GIỚI THIỆU TỔNG QUAN (2 phút)

### Scene 1: Mở đầu (30 giây)
**[Hiển thị slide tiêu đề với logo UTC và tên dự án]**

**Vũ Nhật Thanh:**
> "Xin chào thầy/cô và các bạn. Em là Vũ Nhật Thanh, thay mặt nhóm xin phép được giới thiệu đồ án môn Lập trình trực quan với đề tài: **Hệ thống Quản lý Thư viện** áp dụng cho thư viện Đại học Giao thông Vận tải.
> 
> Nhóm em gồm 3 thành viên:
> - **Vũ Nhật Thanh** - Thiết kế CSDL, tinh chỉnh GUI, căn chỉnh giao diện
> - **Đỗ Văn Đức** - Thiết kế chức năng quản lý danh mục và sách
> - **Hoàng Phú Dũng** - Thiết kế chức năng mượn/trả và báo cáo"

### Scene 2: Giới thiệu công nghệ và tính năng (1 phút)
**[Hiển thị slide tổng quan công nghệ]**

**Vũ Nhật Thanh:**
> "Dự án được xây dựng trên nền tảng **.NET 8** với công nghệ **WinForms** và sử dụng **SQL Server** làm hệ quản trị cơ sở dữ liệu. 
> 
> Hệ thống bao gồm 5 nhóm chức năng chính:
> 
> 1. **Quản lý danh mục**: Thể loại sách, tác giả, nhà xuất bản, khoa/phòng ban
> 2. **Quản lý sách**: Quản lý đầu sách (BookTitle) và bản sao vật lý (BookCopy)
> 3. **Quản lý độc giả**: CRUD thông tin sinh viên, giảng viên, cán bộ với mã tự động
> 4. **Nghiệp vụ mượn/trả**: Mượn sách (F1), trả sách (F2), quản lý phiếu mượn (F3) với tính năng thông minh
> 5. **Báo cáo thống kê**: Dashboard real-time và báo cáo tồn kho
> 
> Đặc biệt, hệ thống được tối ưu cho môi trường thư viện đại học với dữ liệu mẫu thực tế về sách chuyên ngành GTVT như 'Cơ học kết cấu', 'Thiết kế đường ô tô', 'Sức bền vật liệu'..."

### Scene 3: Kiến trúc 3-Layer (30 giây)
**[Hiển thị sơ đồ kiến trúc 3-Layer với mũi tên chỉ luồng dữ liệu]**

**Vũ Nhật Thanh:**
> "Về kiến trúc, hệ thống được thiết kế theo mô hình **3 lớp chuẩn (3-Layer Architecture)**:
> 
> - **Presentation Layer (Forms/)**: Giao diện Windows Forms, xử lý tương tác người dùng
> - **Business Logic Layer (BLL/)**: Chứa logic nghiệp vụ như AuthService, BookService, LoanService
> - **Data Access Layer (DAL/)**: DatabaseHelper xử lý kết nối và truy vấn SQL Server
> 
> Lợi ích của mô hình này:
> - Tách biệt rõ ràng giữa giao diện, logic và dữ liệu
> - Dễ bảo trì và mở rộng
> - Có thể thay đổi CSDL mà không ảnh hưởng đến giao diện
> - Tái sử dụng code hiệu quả"

---

## PHẦN 1.2: DEMO ĐĂNG NHẬP VÀ DASHBOARD (1 phút 30 giây)

### Scene 4: Chạy ứng dụng và đăng nhập (1 phút)
**[Chạy ứng dụng từ Visual Studio hoặc file .exe]**

**Vũ Nhật Thanh:**
> "Bây giờ em xin demo ứng dụng. Đầu tiên là màn hình đăng nhập."

**Thao tác:**
1. Hiện LoginForm
2. Nhập username: `thu.huong`
3. Nhập password: `123`
4. Click **Đăng nhập**

**Vũ Nhật Thanh:**
> "Hệ thống hỗ trợ 3 loại tài khoản chính:
> - **Admin** (admin/admin@123) - Toàn quyền hệ thống
> - **Thủ thư** (thu.huong/123) - Mượn/trả sách, quản lý độc giả
> - **Quản lý kho** (van.minh/123) - Nhập sách, quản lý kho
> 
> Đặc biệt, mật khẩu được mã hóa bằng **SHA2-512 kết hợp với Salt** (GUID) để đảm bảo bảo mật. Mỗi tài khoản có một Salt duy nhất, ngay cả Admin cũng không thể xem mật khẩu gốc trong CSDL. Điều này giúp chống tấn công Rainbow Table."

### Scene 5: Dashboard (30 giây)
**[Sau khi đăng nhập, hiện MainForm với Dashboard]**

**Vũ Nhật Thanh:**
> "Sau khi đăng nhập, hệ thống hiển thị Dashboard với các thống kê real-time:
> - Tổng số sách trong thư viện
> - Tổng số độc giả đang hoạt động
> - Số sách đang được mượn
> - Số phiếu mượn quá hạn cần xử lý
> 
> Menu bar được tổ chức theo nhóm chức năng: Hệ thống, Danh mục, Sách, Độc giả, Giao dịch, Báo cáo. Người dùng cũng có thể dùng phím tắt **F1** (Mượn sách), **F2** (Trả sách), **F3** (Quản lý phiếu mượn) để truy cập nhanh."

**[Di chuột qua các menu để giới thiệu, rồi chuyển sang phần kỹ thuật]**

---

## PHẦN 1.3: KỸ THUẬT CSDL NÂNG CAO (3 phút)

### Scene 6: Computed Columns - Mã tự động sinh (1 phút)
**[Mở SQL Server Management Studio, kết nối đến LibraryDB]**

**Vũ Nhật Thanh:**
> "Bây giờ em xin giới thiệu các kỹ thuật CSDL nâng cao mà nhóm đã áp dụng. Đầu tiên là **Computed Columns**."

**Thao tác:**
1. Mở SSMS, expand database LibraryDB
2. Right-click bảng `Employee` → Design
3. Chỉ vào cột `EmployeeCode` (có icon computed)
4. Xem công thức: `('NV' + RIGHT('00000' + CAST(EmployeeId AS VARCHAR), 5))`

**Vũ Nhật Thanh:**
> "Computed Column là cột được tính toán tự động dựa trên công thức. Ví dụ, cột `EmployeeCode` được sinh từ `EmployeeId`:
> 
> - EmployeeId = 1 → EmployeeCode = 'NV00001'
> - EmployeeId = 15 → EmployeeCode = 'NV00015'
> 
> Tương tự với các bảng khác:
> - Reader: DG00001, DG00002... (DG = Độc Giả)
> - BookTitle: S00001, S00002... (S = Sách)
> - Loan: PM00001, PM00002... (PM = Phiếu Mượn)"

**[Chạy query để demo]**
```sql
-- Xem mã tự động sinh
SELECT EmployeeId, EmployeeCode, FullName FROM Employee;
SELECT ReaderId, ReaderCode, FullName FROM Reader;
SELECT BookTitleId, BookCode, Name FROM BookTitle;
```

**Vũ Nhật Thanh:**
> "Ưu điểm:
> - Không cần viết code sinh mã trong ứng dụng
> - Đảm bảo tính nhất quán
> - Tự động cập nhật khi có bản ghi mới
> - Giảm lỗi do nhập tay"

### Scene 7: Triggers - Logic nghiệp vụ tự động (1 phút 30 giây)
**[Vẫn trong SSMS]**

**Vũ Nhật Thanh:**
> "Kỹ thuật thứ 2 là **Triggers** - đoạn code tự động chạy khi có sự kiện INSERT/UPDATE/DELETE."

**Thao tác:**
1. Expand Programmability → Database Triggers
2. Xem danh sách triggers
3. Double-click `trg_CheckAvailableBeforeLoan` để xem code

**Vũ Nhật Thanh:**
> "Hệ thống sử dụng 2 Trigger quan trọng:
> 
> **1. trg_CheckAvailableBeforeLoan** - Chạy khi INSERT vào bảng LoanDetail (mượn sách):
> - Kiểm tra sách có đang ở trạng thái 'Sẵn sàng' không
> - Nếu sách đang được mượn hoặc bảo trì → ROLLBACK transaction và báo lỗi
> - Nếu OK → Tự động chuyển trạng thái sách từ 'Sẵn sàng' sang 'Đang mượn'
> 
> Logic này chặn được lỗi **Double Booking** - 2 người cùng mượn 1 cuốn sách."

**[Scroll xuống xem trigger thứ 2]**
```sql
-- Xem trigger trả sách
SELECT OBJECT_DEFINITION(OBJECT_ID('trg_UpdateBookStatusOnReturn'));
```

**Vũ Nhật Thanh:**
> "**2. trg_UpdateBookStatusOnReturn** - Chạy khi UPDATE ActualReturnDate (trả sách):
> - Đọc `ReturnConditionId` (tình trạng sách lúc trả)
> - Nếu = 6 (Mất) → Chuyển trạng thái sang 'Đã mất'
> - Nếu = 5 (Rách nát/Hư nặng) → Chuyển sang 'Bảo trì'
> - Các trường hợp khác → Chuyển về 'Sẵn sàng'
> 
> Điều này đảm bảo sách hư hỏng không bị cho mượn tiếp, cần sửa chữa trước.
> 
> **Ưu điểm của Trigger:**
> - Logic nghiệp vụ được đảm bảo ở tầng CSDL
> - Không phụ thuộc vào code ứng dụng
> - Tự động chạy, không cần gọi thủ công
> - Đảm bảo tính toàn vẹn dữ liệu (Data Integrity)"

### Scene 8: Stored Procedure với Table-Valued Parameter (30 giây)
**[Vẫn trong SSMS]**

**Vũ Nhật Thanh:**
> "Kỹ thuật thứ 3 là **Stored Procedure với Table-Valued Parameter (TVP)**."

**Thao tác:**
1. Expand Programmability → Stored Procedures
2. Tìm `sp_CreateLoan`
3. Right-click → Script Stored Procedure as → CREATE To → New Query Window

**Vũ Nhật Thanh:**
> "Stored Procedure `sp_CreateLoan` nhận vào một **bảng dữ liệu** chứa danh sách sách mượn:
> 
> ```sql
> CREATE PROCEDURE sp_CreateLoan
>     @ReaderId INT,
>     @EmployeeId INT,
>     @LoanItemsList udt_LoanItems READONLY,  -- Table-Valued Parameter
>     @Note NVARCHAR(500) = NULL
> ```
> 
> Ưu điểm:
> - Mượn nhiều sách (VD: 5 cuốn) chỉ cần **1 lần gọi DB** thay vì 5 lần
> - Tất cả dữ liệu được insert trong **1 transaction** duy nhất
> - Đảm bảo tính **nguyên tử (Atomicity)**: hoặc tất cả thành công, hoặc tất cả rollback
> - Tăng hiệu suất đáng kể, giảm network overhead"

**[Chỉ vào code để giải thích]**
```sql
-- User-Defined Table Type
CREATE TYPE udt_LoanItems AS TABLE (
    CopyId INT,
    ExpiredDate DATE,
    LoanConditionId INT
);
```

---

## PHẦN 1.4: BẢO MẬT VÀ PHÂN QUYỀN (1 phút)

### Scene 9: Mã hóa mật khẩu SHA2-512 + Salt (30 giây)
**[Quay lại SSMS, xem bảng Account]**

**Vũ Nhật Thanh:**
> "Về bảo mật, hệ thống sử dụng **SHA2-512 kết hợp với Salt (GUID)** để mã hóa mật khẩu."

**Thao tác:**
```sql
-- Xem cấu trúc mã hóa
SELECT Username, PasswordHash, PasswordSalt FROM Account WHERE Username = 'admin';
```

**Vũ Nhật Thanh:**
> "Quy trình mã hóa:
> 1. Mỗi tài khoản có một **Salt duy nhất** (GUID ngẫu nhiên)
> 2. PasswordHash = **SHA2_512(Password + Salt)**
> 3. Khi đăng nhập, hệ thống hash input password với salt của user và so sánh
> 
> Ví dụ:
> - Password gốc: 'admin@123'
> - Salt: '7B3F9A12-5C8E-4D6F-A1B2-C3D4E5F6A7B8'
> - PasswordHash: 'E8A4...3F2D' (512 bit = 64 ký tự hex)
> 
> **Lợi ích:**
> - Ngay cả Admin cũng không thể xem mật khẩu gốc
> - Chống tấn công **Rainbow Table** (bảng hash dựng sẵn)
> - Mỗi mật khẩu giống nhau cũng có hash khác nhau do Salt khác nhau"

### Scene 10: Phân quyền theo Role (30 giây)
**[Quay lại ứng dụng, đăng xuất]**

**Vũ Nhật Thanh:**
> "Hệ thống phân quyền dựa trên Role (vai trò):"

**Thao tác:**
1. Đăng xuất tài khoản thủ thư
2. Đăng nhập lại với: `huy.pq.22` / `123` (Sinh viên)
3. Sau khi đăng nhập, menu bị hạn chế

**Vũ Nhật Thanh:**
> "Như các bạn thấy, tài khoản Sinh viên chỉ được:
> - Xem thông tin cá nhân
> - Xem lịch sử mượn/trả của mình
> 
> **Không có quyền:**
> - Quản lý sách, độc giả
> - Mượn/trả sách (chỉ thủ thư mới được)
> - Xem báo cáo hệ thống
> 
> Hệ thống có **3 Role chính:**
> - **Admin**: Toàn quyền (Quản lý nhân viên, tài khoản, cấu hình hệ thống)
> - **Thủ thư**: Mượn/trả sách, quản lý độc giả, xem báo cáo
> - **Quản lý kho**: Nhập sách, quản lý kho, báo cáo tồn kho
> 
> Phân quyền được check ở cả **tầng giao diện** (ẩn/hiện menu) và **tầng BLL** (kiểm tra trước khi thực thi)."

---

## PHẦN 1.5: KẾT THÚC PHẦN 1 (30 giây)

**Vũ Nhật Thanh:**
> "Em xin tóm tắt lại phần của mình:
> 
> **Về kiến trúc:**
> - Mô hình 3-Layer chuẩn, dễ bảo trì và mở rộng
> 
> **Về CSDL:**
> - Computed Columns: Mã tự động sinh
> - Triggers: Logic nghiệp vụ tự động, đảm bảo tính toàn vẹn
> - Stored Procedure + TVP: Hiệu suất cao, tính nguyên tử
> 
> **Về bảo mật:**
> - Mã hóa SHA2-512 + Salt
> - Phân quyền Role-Based Access Control
> 
> Em xin chuyển phần demo tiếp theo cho bạn **Đỗ Văn Đức** - sẽ giới thiệu các module quản lý Danh mục, Sách và Độc giả. Xin cảm ơn!"

**[Chuyển mic/camera cho Đỗ Văn Đức]**

---

## PHỤ LỤC: CHECKLIST CHO VŨ NHẬT THANH

### Chuẩn bị trước khi quay
- [ ] Cài đặt và chạy SQL Server
- [ ] Tạo database LibraryDB bằng script `db.sql`
- [ ] Chèn dữ liệu mẫu bằng script `sample_data.sql`
- [ ] Mở sẵn SQL Server Management Studio
- [ ] Build và test ứng dụng không lỗi
- [ ] Chuẩn bị các query SQL để demo (copy sẵn vào file .txt)
- [ ] Test đăng nhập với các tài khoản: admin, thu.huong, huy.pq.22

### Slide cần chuẩn bị
- [ ] Slide 1: Tiêu đề dự án + logo UTC + tên nhóm
- [ ] Slide 2: Công nghệ sử dụng (.NET 8, WinForms, SQL Server)
- [ ] Slide 3: Sơ đồ kiến trúc 3-Layer (có mũi tên luồng dữ liệu)
- [ ] Slide 4: Tóm tắt kỹ thuật CSDL (Computed Columns, Triggers, TVP)

### Các điểm cần nhấn mạnh
1. ✅ Mô hình 3-Layer → Dễ bảo trì, mở rộng
2. ✅ Computed Columns → Mã tự động, không cần code
3. ✅ Triggers → Logic tự động, đảm bảo toàn vẹn dữ liệu
4. ✅ TVP → Hiệu suất cao, tính nguyên tử
5. ✅ SHA2-512 + Salt → Bảo mật tốt nhất
6. ✅ Role-Based Access Control → Phân quyền rõ ràng

### Lưu ý khi demo
- ⚠️ Nói chậm rãi, rõ ràng khi giải thích các khái niệm kỹ thuật
- ⚠️ Zoom in màn hình SSMS khi cần
- ⚠️ Di chuyển con trỏ chuột để highlight vùng quan trọng
- ⚠️ Pause 2-3 giây sau mỗi query để khán giả đọc kết quả
- ⚠️ Không đọc code quá chi tiết, chỉ giải thích ý nghĩa

### Câu hỏi dự kiến từ giảng viên
**Q: Tại sao dùng Computed Column thay vì sinh mã trong code?**
> A: Computed Column đảm bảo mã được sinh tự động ở tầng CSDL, không phụ thuộc vào code. Nếu có nhiều ứng dụng kết nối vào cùng 1 DB (VD: Web + Mobile + Desktop), mã vẫn nhất quán.

**Q: Trigger có làm chậm hệ thống không?**
> A: Trigger chạy rất nhanh (micro-second) và chạy trong transaction của query chính. Lợi ích đảm bảo tính toàn vẹn dữ liệu lớn hơn nhiều so với overhead nhỏ.

**Q: SHA2-512 có an toàn hơn MD5/SHA1 không?**
> A: Có, SHA2-512 an toàn hơn nhiều. MD5 và SHA1 đã bị phá vỡ, không nên dùng cho mật khẩu. SHA2-512 + Salt hiện tại vẫn là chuẩn bảo mật tốt.

---

**Chúc Vũ Nhật Thanh trình bày thành công! 🎓**

_Thời lượng: 6-7 phút_  
_Phần tiếp theo: Đỗ Văn Đức (Quản lý Danh mục & Sách)_
