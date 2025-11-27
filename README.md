# Hệ thống Quản lý Thư viện (Library Management System)

## Tổng quan
Ứng dụng WinForms .NET 8 quản lý thư viện với đầy đủ chức năng mượn/trả sách, quản lý độc giả, kho sách và báo cáo.

## Yêu cầu hệ thống
- .NET 8 SDK
- SQL Server (2019 trở lên)
- Visual Studio 2022 (khuyến nghị)

## Cài đặt

### 1. Tạo cơ sở dữ liệu
1. Mở SQL Server Management Studio
2. Chạy file `db.sql` để tạo cấu trúc database LibraryDB
3. Chạy file `sample_data.sql` để thêm dữ liệu mẫu

### 2. Cấu hình Connection String
Mở file `App.config` và chỉnh sửa connection string nếu cần:
```xml
<connectionStrings>
    <add name="LibraryDB" 
         connectionString="Server=localhost;Database=LibraryDB;Integrated Security=true;TrustServerCertificate=True;" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

**Lưu ý**: Nếu không có file `App.config`, connection string mặc định trong `DAL/DatabaseHelper.cs` sẽ được sử dụng.

### 3. Chạy ứng dụng
- Mở solution trong Visual Studio 2022
- Build và Run (F5)

## Tài khoản đăng nhập mẫu

### Tài khoản Admin
- Username: `admin`
- Password: `admin@123`
- Quyền: Toàn quyền hệ thống

### Tài khoản Thủ thư
- Username: `thu.huong`
- Password: `123`
- Quyền: Mượn/trả sách, quản lý độc giả

### Tài khoản Quản lý kho
- Username: `van.minh`
- Password: `123`
- Quyền: Quản lý kho sách, nhập sách

### Tài khoản Sinh viên
- Username: `huy.pq.22` hoặc `kiet.ht.21`
- Password: `123`
- Quyền: Xem thông tin cá nhân

## Tính năng chính

### 1. Hệ thống & Đăng nhập
- ✅ Đăng nhập với mã hóa SHA2_512 + Salt
- ✅ Đổi mật khẩu
- ✅ Quản lý phiên làm việc
- ✅ Dashboard với thống kê real-time

### 2. Quản lý Danh mục
- ✅ Thể loại sách (CategoryManagementForm)
- ✅ Tác giả (AuthorManagementForm)
- ✅ Nhà xuất bản (PublisherManagementForm)
- ✅ Khoa/Phòng ban (DepartmentManagementForm)

### 3. Quản lý Sách
- ✅ Quản lý đầu sách (BookManagementForm - Book Titles)
- ✅ Quản lý kho sách (BookCopyManagementForm - Book Copies)
- ✅ Form chi tiết sách (BookDetailForm, BookCopyDetailForm)
- ✅ Tìm kiếm nâng cao với real-time search
- ✅ Mã sách tự động sinh (S00001, S00002...)

### 4. Quản lý Độc giả
- ✅ CRUD thông tin độc giả (ReaderManagementForm)
- ✅ Form chi tiết độc giả (ReaderDetailForm)
- ✅ Mã độc giả tự động sinh (DG00001, DG00002...)
- ✅ Phân loại theo loại độc giả (SV, GV, CBCNV...)
- ✅ Lịch sử mượn trả
- ✅ Chọn độc giả khi có nhiều kết quả trùng tên (ReaderPickerForm)

### 5. Mượn/Trả sách (F1/F2)
- ✅ **BorrowBookForm**: Mượn sách với Table-Valued Parameter
- ✅ **ReturnBookForm**: Trả sách với tính năng thông minh
  - Tự động tính tiền phạt quá hạn
  - Cập nhật tình trạng sách (Bảo trì/Mất/Sẵn sàng)
  - Không cần chọn lại độc giả khi trả nhiều sách
- ✅ Quét mã vạch (Barcode Scanner support)
- ✅ Trigger tự động kiểm tra trạng thái
- ✅ Chặn mượn sách đang được mượn (Double Booking Prevention)
- ✅ Giới hạn mượn tối đa 5 cuốn/độc giả

### 6. Quản lý Phiếu mượn & Báo cáo
- ✅ Quản lý phiếu mượn (LoanManagementForm) - F3
- ✅ Báo cáo tồn kho (InventoryReportForm)
- ✅ Thống kê dashboard

## Kiến trúc

### Layer Architecture
```
LTTQ-QLTV/
├── DAL/                           # Data Access Layer
│   └── DatabaseHelper.cs          # ADO.NET helper với App.config support
├── Models/                        # Entity Models
│   ├── Account.cs
│   ├── Employee.cs
│   ├── Reader.cs
│   ├── BookTitle.cs
│   ├── BookCopy.cs
│   ├── Loan.cs
│   └── MasterData.cs
├── BLL/                           # Business Logic Layer
│   ├── AuthService.cs
│   ├── EmployeeService.cs
│   ├── ReaderService.cs
│   ├── BookService.cs
│   ├── LoanService.cs
│   ├── DashboardService.cs
│   └── MasterDataService.cs
├── Forms/                         # Presentation Layer
│   ├── LoginForm.cs               # Đăng nhập
│   ├── MainForm.cs                # Form chính
│   │
│   ├── ReaderManagementForm.cs    # Quản lý độc giả
│   ├── ReaderDetailForm.cs        # Chi tiết độc giả
│   ├── ReaderPickerForm.cs        # Chọn độc giả (nhiều kết quả)
│   │
│   ├── BookManagementForm.cs      # Quản lý đầu sách
│   ├── BookDetailForm.cs          # Chi tiết đầu sách
│   ├── BookCopyManagementForm.cs  # Quản lý bản sao sách
│   ├── BookCopyDetailForm.cs      # Chi tiết bản sao
│   │
│   ├── BorrowBookForm.cs          # Mượn sách (F1)
│   ├── ReturnBookForm.cs          # Trả sách (F2)
│   ├── LoanManagementForm.cs      # Quản lý phiếu mượn (F3)
│   │
│   ├── CategoryManagementForm.cs  # Quản lý thể loại
│   ├── CategoryDetailForm.cs
│   ├── AuthorManagementForm.cs    # Quản lý tác giả
│   ├── AuthorDetailForm.cs
│   ├── PublisherManagementForm.cs # Quản lý nhà xuất bản
│   ├── PublisherDetailForm.cs
│   ├── DepartmentManagementForm.cs # Quản lý khoa/phòng ban
│   ├── DepartmentDetailForm.cs
│   │
│   └── InventoryReportForm.cs     # Báo cáo tồn kho
├── Utilities/
│   └── SessionManager.cs          # Session management
├── App.config                     # Configuration file
├── db.sql                         # Database schema
├── sample_data.sql                # Sample data
└── Program.cs                     # Entry point
```

### Database Features
- ✅ Computed Columns (Mã tự động)
- ✅ Triggers (Nghiệp vụ mượn/trả)
- ✅ Stored Procedures (TVP support)
- ✅ Views (Làm phẳng dữ liệu)
- ✅ Indexes (Tối ưu tìm kiếm)

## Phím tắt
- **F1**: Mở màn hình Mượn sách (BorrowBookForm)
- **F2**: Mở màn hình Trả sách (ReturnBookForm)
- **F3**: Mở màn hình Quản lý Phiếu mượn (LoanManagementForm)
- **Enter**: Xác nhận tìm kiếm/Thêm sách vào giỏ

## Lưu ý kỹ thuật

### Connection String Configuration
Hệ thống hỗ trợ 2 cách cấu hình:

1. **App.config** (Khuyến nghị):
```xml
<connectionStrings>
    <add name="LibraryDB" 
         connectionString="Server=localhost;Database=LibraryDB;Integrated Security=true;TrustServerCertificate=True;" />
</connectionStrings>
```

2. **Fallback trong DatabaseHelper.cs**: Nếu không có App.config, sử dụng connection string mặc định.

### Password Hashing
Hệ thống sử dụng SHA2_512 với Salt (GUID) để bảo mật mật khẩu:
```sql
PasswordHash = HASHBYTES('SHA2_512', Password + Salt)
```

### Table-Valued Parameters
Sử dụng TVP để truyền nhiều sách trong 1 giao dịch mượn:
```csharp
DataTable dtLoanItems = new DataTable();
dtLoanItems.Columns.Add("CopyId", typeof(int));
dtLoanItems.Columns.Add("ExpiredDate", typeof(DateTime));
dtLoanItems.Columns.Add("LoanConditionId", typeof(int));

SqlParameter paramItems = new SqlParameter("@LoanItemsList", SqlDbType.Structured);
paramItems.TypeName = "dbo.udt_LoanItems";
paramItems.Value = dtLoanItems;
```

### Trigger Logic
**Mượn sách**: Tự động kiểm tra trạng thái và chặn nếu không phải "Sẵn sàng"

**Trả sách**: Tự động cập nhật:
- Mất → Đã mất
- Rách nát/Hư nặng → Bảo trì
- Các trường hợp khác → Sẵn sàng

### Windows Forms Designer Support

#### Cấu trúc Form
Mỗi form có 3 files:
1. **`FormName.cs`** - Business logic
2. **`FormName.Designer.cs`** - UI layout (Designer)
3. **`FormName.resx`** - Resources

#### Quy tắc đặt tên controls
- `txt` - TextBox (ví dụ: `txtUsername`, `txtSearch`)
- `btn` - Button (ví dụ: `btnLogin`, `btnSave`)
- `lbl` - Label (ví dụ: `lblTitle`, `lblReaderInfo`)
- `dgv` - DataGridView (ví dụ: `dgvReaders`, `dgvBorrowedBooks`)
- `cbo` - ComboBox (ví dụ: `cboLoanCondition`, `cboStatus`)
- `dtp` - DateTimePicker (ví dụ: `dtpExpiredDate`)

## Mở rộng tương lai
- [ ] Export báo cáo Excel
- [ ] Thống kê nâng cao với biểu đồ

## Troubleshooting

### Build Errors

**Lỗi**: `MSB3027: Could not copy file. The file is locked by process`
```
MSB3027: Unable to copy file. The file is locked by: "LTTQ-QLTV (xxxx)"
```
**Giải pháp**: 
1. Đóng tất cả cửa sổ ứng dụng đang chạy
2. Kiểm tra Task Manager và kill process `LTTQ-QLTV.exe` nếu còn tồn tại
3. Build lại: `Ctrl+Shift+B`

### Designer Errors

**Lỗi**: `The service 'System.Windows.Forms.Design.IUIService' must be installed`

**Nguyên nhân**: Visual Studio Designer Service gặp vấn đề, thường do:
- Designer cache bị corrupt
- Project đang build/run trong background
- Có xung đột trong Designer.cs

**Giải pháp** (thực hiện theo thứ tự):

1. **Restart Visual Studio** (Khuyến nghị thử đầu tiên)
   - Đóng tất cả ứng dụng đang chạy
   - Đóng Visual Studio hoàn toàn
   - Mở lại và thử mở Designer

2. **Clean và Rebuild**
   ```
   Build → Clean Solution
   Build → Rebuild Solution (Ctrl+Shift+B)
   ```

3. **Xóa thư mục cache** (nếu vẫn lỗi)
   - Đóng Visual Studio
   - Xóa các thư mục: `bin`, `obj`, `.vs` (ẩn)
   - Mở lại và Rebuild

4. **Clear Visual Studio Component Cache**
   - Đóng Visual Studio
   - Xóa thư mục: `C:\Users\[User]\AppData\Local\Microsoft\VisualStudio\17.0_xxxxxxxx\ComponentModelCache`
   - Khởi động lại Visual Studio

**Lưu ý**: Nếu vẫn không được, xem xét Repair Visual Studio Installer.

### Runtime Errors

**Lỗi**: `Connection string error` hoặc `Cannot open database`

**Giải pháp**: 
1. Kiểm tra SQL Server đang chạy
2. Kiểm tra connection string trong `App.config`
3. Test connection bằng SQL Server Management Studio
4. Đảm bảo database `LibraryDB` đã được tạo (chạy `db.sql`)

**Lỗi**: Thiếu stored procedure hoặc table

**Giải pháp**: 
1. Chạy lại file `db.sql` để tạo đầy đủ cấu trúc database
2. Chạy `sample_data.sql` để thêm dữ liệu mẫu

## Tác giả
Hệ thống Quản lý Thư viện - LTTQ-QLTV

Phát triển trên .NET 8.0 & SQL Server

## License
Educational Project - UTC (University of Transport and Communications)

