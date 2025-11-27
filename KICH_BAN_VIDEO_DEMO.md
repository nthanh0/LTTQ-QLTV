# KỊCH BẢN VIDEO DEMO - HỆ THỐNG QUẢN LÝ THƯ VIỆN
## Đồ án Lập trình trực quan - ĐH Giao thông Vận tải

---

## THÔNG TIN DỰ ÁN

**Tên đồ án:** Hệ thống Quản lý Thư viện (Library Management System)  
**Công nghệ:** .NET 8 WinForms + SQL Server  
**Nhóm thực hiện:**
- Vũ Nhật Thanh - Thiết kế CSDL, tinh chỉnh GUI, căn chỉnh giao diện
- Đỗ Văn Đức - Thiết kế chức năng các form
- Hoàng Phú Dũng - Thiết kế chức năng các form

**Thời lượng video dự kiến:** 15-20 phút

---

## PHẦN 1: GIỚI THIỆU TỔNG QUAN (2 phút)

### Scene 1.1: Mở đầu (30 giây)
**[Hiển thị slide tiêu đề]**

**Người thuyết trình:**
> "Xin chào thầy/cô và các bạn. Hôm nay nhóm em xin phép được giới thiệu đồ án môn Lập trình trực quan với đề tài: **Hệ thống Quản lý Thư viện** áp dụng cho thư viện Đại học Giao thông Vận tải."

### Scene 1.2: Giới thiệu đề tài (1 phút)
**[Hiển thị slide tổng quan]**

**Người thuyết trình:**
> "Dự án của chúng em được xây dựng trên nền tảng .NET 8 với công nghệ WinForms và sử dụng SQL Server làm hệ quản trị cơ sở dữ liệu. Hệ thống bao gồm các chức năng chính sau:
> 
> 1. **Quản lý danh mục**: Thể loại sách, tác giả, nhà xuất bản, khoa/phòng ban
> 2. **Quản lý sách**: Quản lý đầu sách và bản sao vật lý
> 3. **Quản lý độc giả**: CRUD thông tin sinh viên, giảng viên, cán bộ
> 4. **Nghiệp vụ mượn/trả**: Mượn sách (F1), trả sách (F2), quản lý phiếu mượn (F3)
> 5. **Báo cáo thống kê**: Dashboard và báo cáo tồn kho"

### Scene 1.3: Kiến trúc hệ thống (30 giây)
**[Hiển thị sơ đồ kiến trúc 3-Layer]**

**Người thuyết trình:**
> "Hệ thống được thiết kế theo mô hình 3 lớp chuẩn:
> - **DAL (Data Access Layer)**: Xử lý kết nối và truy vấn CSDL
> - **BLL (Business Logic Layer)**: Xử lý logic nghiệp vụ
> - **Presentation Layer**: Giao diện Windows Forms
> 
> Đặc biệt, em đã áp dụng các kỹ thuật CSDL nâng cao như Computed Columns, Triggers, Stored Procedures với Table-Valued Parameters, và Views để tối ưu hóa hiệu suất."

---

## PHẦN 2: DEMO CHỨC NĂNG ĐĂNG NHẬP VÀ DASHBOARD (2 phút)

### Scene 2.1: Đăng nhập với quyền Thủ thư (1 phút)
**[Chạy ứng dụng, hiện màn hình LoginForm]**

**Người thuyết trình:**
> "Đầu tiên, em xin demo chức năng đăng nhập. Hệ thống hỗ trợ 3 loại tài khoản: Admin, Thủ thư, và Quản lý kho."

**Thao tác:**
1. Nhập username: `thu.huong`
2. Nhập password: `123`
3. Click nút **Đăng nhập**

**Người thuyết trình:**
> "Hệ thống sử dụng thuật toán mã hóa SHA2-512 kết hợp với Salt để đảm bảo bảo mật mật khẩu. Mỗi mật khẩu được hash với một Salt duy nhất (GUID) trước khi lưu vào CSDL."

### Scene 2.2: Màn hình chính và Dashboard (1 phút)
**[Sau khi đăng nhập thành công, hiện MainForm]**

**Người thuyết trình:**
> "Sau khi đăng nhập, hệ thống chuyển đến màn hình chính với Dashboard hiển thị các thống kê real-time:
> - Tổng số sách trong thư viện
> - Tổng số độc giả đang hoạt động
> - Số sách đang được mượn
> - Số phiếu mượn quá hạn cần xử lý
> 
> Giao diện menu bar bao gồm các nhóm chức năng: Hệ thống, Danh mục, Sách, Độc giả, Giao dịch, và Báo cáo. Người dùng cũng có thể sử dụng phím tắt F1, F2, F3 để truy cập nhanh các chức năng mượn/trả sách."

**Thao tác:**
- Di chuột qua các menu để giới thiệu
- Chỉ vào các thống kê trên Dashboard

---

## PHẦN 3: QUẢN LÝ DANH MỤC (3 phút)

### Scene 3.1: Quản lý Thể loại sách (1 phút)
**[Click Menu: Danh mục → Thể loại sách]**

**Người thuyết trình:**
> "Đầu tiên là module quản lý Thể loại sách. Giao diện hiển thị danh sách các thể loại hiện có như 'Giáo trình - Công trình', 'Giáo trình - CNTT', 'Sách tham khảo Kỹ thuật'..."

**Thao tác:**
1. Click nút **Thêm mới**
2. Nhập Mã thể loại: `GT-KT`
3. Nhập Tên thể loại: `Giáo trình - Kinh tế`
4. Click **Lưu**

**Người thuyết trình:**
> "Form chi tiết thể loại cho phép thêm mới, sửa và xóa. Hệ thống sẽ kiểm tra ràng buộc dữ liệu và thông báo lỗi nếu vi phạm (ví dụ: mã trùng, tên để trống)."

### Scene 3.2: Quản lý Tác giả (1 phút)
**[Click Menu: Danh mục → Tác giả]**

**Người thuyết trình:**
> "Tiếp theo là module quản lý Tác giả. Danh sách hiển thị các tác giả quen thuộc trong ngành Giao thông Vận tải như GS.TS. Nguyễn Xuân Trục, PGS.TS. Phạm Duy Hữu..."

**Thao tác:**
1. Nhập từ khóa tìm kiếm: `Robert`
2. Kết quả hiện ra: Robert C. Martin
3. Double-click để xem chi tiết
4. Hiển thị thông tin: Tên, Ghi chú, Danh sách sách đã viết

**Người thuyết trình:**
> "Chức năng tìm kiếm real-time giúp lọc nhanh tác giả theo tên. Khi xem chi tiết, hệ thống hiển thị danh sách các đầu sách mà tác giả đã viết."

### Scene 3.3: Quản lý Nhà xuất bản và Khoa (1 phút)
**[Click Menu: Danh mục → Nhà xuất bản]**

**Người thuyết trình:**
> "Tương tự, module Nhà xuất bản quản lý thông tin các NXB như NXB Giao thông vận tải, NXB Xây dựng, NXB Khoa học và Kỹ thuật..."

**[Click Menu: Danh mục → Khoa/Phòng ban]**

**Người thuyết trình:**
> "Module Khoa/Phòng ban quản lý các đơn vị trong trường như Khoa Công trình, Khoa CNTT, Khoa Cơ khí... Thông tin này được liên kết với độc giả để phân loại theo khoa."

---

## PHẦN 4: QUẢN LÝ SÁCH (3 phút)

### Scene 4.1: Quản lý Đầu sách (1 phút 30 giây)
**[Click Menu: Sách → Quản lý Đầu sách]**

**Người thuyết trình:**
> "Module Quản lý Đầu sách (Book Title) quản lý thông tin chung về một đầu sách, bao gồm tên sách, tác giả, NXB, năm xuất bản, số trang, giá tiền, thể loại."

**Thao tác:**
1. Tìm kiếm: `Cơ học kết cấu`
2. Kết quả hiển thị: Cơ học kết cấu Tập 1, Tập 2
3. Double-click vào "Cơ học kết cấu Tập 1"
4. Form chi tiết hiển thị:
   - Mã sách: S00001 (tự động sinh)
   - Tên sách: Cơ học kết cấu (Tập 1)
   - Tác giả: Nguyễn Đình Thám
   - NXB: NXB Xây dựng
   - Năm XB: 2020
   - Số trang: 350
   - Giá tiền: 85,000 VNĐ
   - Thể loại: Giáo trình - Công trình

**Người thuyết trình:**
> "Đặc biệt, mã sách được sinh tự động theo định dạng S00001, S00002... bằng Computed Column trong CSDL. Một đầu sách có thể có nhiều tác giả, được quản lý qua bảng liên kết BookTitleAuthor."

### Scene 4.2: Quản lý Bản sao sách (1 phút 30 giây)
**[Click Menu: Sách → Quản lý Kho sách (Bản sao)]**

**Người thuyết trình:**
> "Module Quản lý Bản sao sách (Book Copy) quản lý từng cuốn sách vật lý trong kho. Mỗi bản sao có barcode riêng, vị trí lưu trữ, tình trạng và trạng thái."

**Thao tác:**
1. Hiển thị danh sách bản sao với các cột:
   - Barcode (VD: UTC-S01-C01)
   - Tên sách
   - Trạng thái (Sẵn sàng/Đang mượn/Bảo trì)
   - Tình trạng (Mới/Tốt/Cũ/Hư hỏng)
   - Vị trí (VD: Kệ A1-T1)
   
2. Click vào nút **Thêm bản sao mới**
3. Chọn đầu sách: Cơ học kết cấu Tập 2
4. Nhập Barcode: `UTC-S02-C11`
5. Chọn vị trí: `Kệ A1-T2`
6. Chọn trạng thái: Sẵn sàng
7. Chọn tình trạng: Mới
8. Nhập ngày nhập kho: (ngày hiện tại)
9. Click **Lưu**

**Người thuyết trình:**
> "Hệ thống phân biệt rõ 2 khái niệm:
> - **Trạng thái** (Status): Sẵn sàng, Đang mượn, Bảo trì, Đã mất, Thanh lý - Thể hiện sách có thể mượn không
> - **Tình trạng** (Condition): Mới, Tốt, Cũ, Hư hỏng nhẹ, Rách nát - Thể hiện chất lượng vật lý
> 
> Khi sách được mượn hoặc trả, Trigger sẽ tự động cập nhật trạng thái."

---

## PHẦN 5: QUẢN LÝ ĐỘC GIẢ (2 phút)

### Scene 5.1: Danh sách độc giả (1 phút)
**[Click Menu: Độc giả → Quản lý Độc giả]**

**Người thuyết trình:**
> "Module Quản lý Độc giả quản lý thông tin sinh viên, giảng viên, và cán bộ có thẻ thư viện."

**Thao tác:**
1. Hiển thị danh sách độc giả với các thông tin:
   - Mã độc giả (DG00001, DG00002...)
   - Họ tên
   - Loại độc giả (Sinh viên/Giảng viên/CBCNV)
   - Khoa
   - Email
   
2. Tìm kiếm độc giả: Nhập `Phạm Quang Huy`
3. Kết quả hiển thị độc giả mã DG00001

**Người thuyết trình:**
> "Mã độc giả cũng được tự động sinh theo định dạng DG00001, DG00002... (DG = Độc Giả). Hệ thống hỗ trợ ReaderPickerForm khi tìm kiếm có nhiều kết quả trùng tên."

### Scene 5.2: Chi tiết độc giả và lịch sử mượn (1 phút)
**[Double-click vào độc giả Phạm Quang Huy]**

**Người thuyết trình:**
> "Form chi tiết độc giả hiển thị đầy đủ thông tin cá nhân và lịch sử mượn/trả sách."

**Thao tác:**
1. Tab **Thông tin cá nhân**:
   - Mã độc giả: DG00001
   - Họ tên: Phạm Quang Huy
   - Giới tính: Nam
   - Ngày sinh: 15/03/2004
   - CMND/CCCD: 001204000001
   - Loại độc giả: Sinh viên
   - Khoa: Khoa Công trình
   - Email: huy.pq.22@st.utc.edu.vn
   
2. Tab **Lịch sử mượn/trả**:
   - Hiển thị bảng các lần mượn trả
   - Cột: Mã phiếu, Ngày mượn, Hạn trả, Ngày trả thực tế, Trạng thái

**Người thuyết trình:**
> "Lịch sử mượn/trả giúp thủ thư theo dõi hành vi của độc giả, phát hiện trường hợp mượn quá hạn thường xuyên hoặc làm hư hỏng sách."

---

## PHẦN 6: NGHIỆP VỤ MƯỢN SÁCH (3 phút)

### Scene 6.1: Mở form Mượn sách (30 giây)
**[Nhấn phím F1 hoặc Menu: Giao dịch → Mượn sách]**

**Người thuyết trình:**
> "Chức năng quan trọng nhất của hệ thống là nghiệp vụ mượn/trả sách. Thủ thư có thể mở nhanh bằng phím tắt F1."

### Scene 6.2: Tìm kiếm độc giả (30 giây)
**[Focus vào ô Tìm độc giả]**

**Thao tác:**
1. Nhập: `Hoàng Tuấn Kiệt` hoặc mã độc giả `DG00003`
2. Nhấn Enter hoặc click nút Tìm
3. Hệ thống hiển thị thông tin độc giả:
   - Mã: DG00003
   - Tên: Hoàng Tuấn Kiệt
   - Loại: Sinh viên
   - Khoa: Khoa CNTT
   - Số sách đang mượn: 0/5

**Người thuyết trình:**
> "Hệ thống hiển thị số sách đang mượn và giới hạn tối đa (5 cuốn). Nếu độc giả đã mượn đủ 5 cuốn, hệ thống sẽ chặn không cho mượn thêm."

### Scene 6.3: Thêm sách vào giỏ mượn (1 phút)
**[Focus vào ô Tìm sách]**

**Thao tác:**
1. Nhập barcode hoặc tên sách: `UTC-S06-C01` (Clean Code)
2. Nhấn Enter
3. Hệ thống hiển thị thông tin sách:
   - Barcode: UTC-S06-C01
   - Tên sách: Clean Code: A Handbook of Agile Software Craftsmanship
   - Tác giả: Robert C. Martin
   - Trạng thái: Sẵn sàng
   
4. Chọn tình trạng lúc mượn: Mới
5. Chọn hạn trả: Cộng 14 ngày (2 tuần cho sách tham khảo)
6. Click **Thêm vào giỏ**
7. Sách xuất hiện trong bảng "Danh sách sách mượn"

8. Tiếp tục thêm sách thứ 2:
   - Nhập: `Cơ học kết cấu` → Chọn UTC-S01-C03
   - Tình trạng mượn: Tốt
   - Hạn trả: 90 ngày (3 tháng cho giáo trình)
   - Click **Thêm vào giỏ**

**Người thuyết trình:**
> "Hệ thống hỗ trợ quét mã vạch bằng máy scanner. Thủ thư có thể thêm nhiều sách vào giỏ trước khi xác nhận mượn. Nếu sách đang được mượn bởi người khác, hệ thống sẽ chặn và thông báo."

### Scene 6.4: Xác nhận mượn (1 phút)
**[Bảng giỏ mượn hiện có 2 cuốn]**

**Thao tác:**
1. Kiểm tra lại danh sách:
   - Clean Code - Hạn: (ngày hiện tại + 14 ngày)
   - Cơ học kết cấu Tập 1 - Hạn: (ngày hiện tại + 90 ngày)
   
2. Nhập ghi chú (tùy chọn): `SV mượn sách phục vụ đồ án môn học`
3. Click nút **Xác nhận mượn**
4. Hệ thống hiển thị:
   - MessageBox: "Mượn sách thành công! Mã phiếu: PM00XXX"
   - In phiếu mượn (nếu cần)

**Người thuyết trình:**
> "Sau khi xác nhận, hệ thống gọi Stored Procedure sp_CreateLoan với Table-Valued Parameter để insert toàn bộ giao dịch trong 1 lần. Trigger trg_CheckAvailableBeforeLoan sẽ tự động:
> 1. Kiểm tra sách có đang 'Sẵn sàng' không
> 2. Chuyển trạng thái sách từ 'Sẵn sàng' sang 'Đang mượn'
> 3. Chặn nếu sách không khả dụng
> 
> Phiếu mượn có mã tự động PM00001, PM00002... và lưu thông tin độc giả, nhân viên thủ thư, ngày mượn, và danh sách sách."

---

## PHẦN 7: NGHIỆP VỤ TRẢ SÁCH (3 phút)

### Scene 7.1: Mở form Trả sách (30 giây)
**[Nhấn phím F2 hoặc Menu: Giao dịch → Trả sách]**

**Người thuyết trình:**
> "Tiếp theo là nghiệp vụ trả sách, mở bằng phím tắt F2. Đây là module thông minh với nhiều tính năng tự động."

### Scene 7.2: Tìm sách cần trả (1 phút)
**[Focus vào ô Tìm sách]**

**Thao tác:**
1. Nhập barcode: `UTC-S06-C01` (Clean Code vừa mượn ở trên)
2. Nhấn Enter
3. Hệ thống tự động load thông tin:
   - Thông tin sách: Barcode, Tên sách, Tác giả
   - **Thông tin phiếu mượn:**
     - Mã phiếu: PM00XXX
     - Độc giả: Hoàng Tuấn Kiệt - DG00003
     - Ngày mượn: (ngày mượn)
     - Hạn trả: (ngày mượn + 14 ngày)
     - Tình trạng lúc mượn: Mới
   - **Tính toán tự động:**
     - Số ngày mượn: X ngày
     - Quá hạn: 0 ngày (nếu trả đúng hạn) hoặc Y ngày (nếu quá hạn)
     - Tiền phạt quá hạn: 0 VNĐ hoặc Y x 5,000 VNĐ

**Người thuyết trình:**
> "Đặc biệt, hệ thống tự động tính tiền phạt quá hạn theo công thức: Số ngày quá hạn x 5,000 VNĐ/ngày. Ví dụ quá hạn 3 ngày = 15,000 VNĐ."

### Scene 7.3: Trả sách bình thường (1 phút)
**[Giả sử trả đúng hạn, sách nguyên vẹn]**

**Thao tác:**
1. Chọn tình trạng lúc trả: **Tốt** (sách còn tốt)
2. Tiền phạt tự động: 0 VNĐ (không quá hạn)
3. Ghi chú: (để trống)
4. Click **Xác nhận trả**
5. MessageBox: "Trả sách thành công!"

**Người thuyết trình:**
> "Khi trả sách, Trigger trg_UpdateBookStatusOnReturn sẽ tự động:
> - Cập nhật trạng thái sách từ 'Đang mượn' về 'Sẵn sàng'
> - Ghi nhận ngày trả thực tế
> - Lưu tình trạng sách lúc trả"

### Scene 7.4: Trả sách có vấn đề (1 phút 30 giây)
**[Tìm sách khác đang được mượn, giả sử quá hạn và hư hỏng]**

**Thao tác:**
1. Nhập barcode: `UTC-S01-C02` (Cơ kết cấu)
2. Hệ thống hiển thị:
   - Độc giả: (tự động load)
   - Ngày mượn: 01/09/2025
   - Hạn trả: 01/12/2025
   - Ngày hiện tại: 23/11/2025
   - **Quá hạn: 22 ngày**
   - **Tiền phạt: 110,000 VNĐ** (tự động tính)
   
3. Chọn tình trạng lúc trả: **Hư hỏng nhẹ** (sách bị rách)
4. Hệ thống cộng thêm phạt hư hỏng: **30,000 VNĐ**
5. **Tổng tiền phạt: 140,000 VNĐ**
6. Ghi chú: `Sách bị rách bìa sau, mất 2 trang`
7. Click **Xác nhận trả**
8. Hệ thống thông báo: 
   - "Trả sách thành công!"
   - "Sách bị hư hỏng, đã chuyển sang trạng thái Bảo trì"

**Người thuyết trình:**
> "Logic thông minh của Trigger:
> - Nếu tình trạng trả = 'Mất' → Chuyển trạng thái sang 'Đã mất'
> - Nếu tình trạng trả = 'Rách nát/Hư nặng' → Chuyển sang 'Bảo trì'
> - Các trường hợp khác → Chuyển về 'Sẵn sàng'
> 
> Điều này giúp quản lý kho sách hiệu quả, tránh cho mượn sách hư hỏng."

---

## PHẦN 8: QUẢN LÝ PHIẾU MƯỢN (2 phút)

### Scene 8.1: Danh sách phiếu mượn (1 phút)
**[Nhấn F3 hoặc Menu: Giao dịch → Quản lý Phiếu mượn]**

**Người thuyết trình:**
> "Module Quản lý Phiếu mượn cho phép thủ thư xem tổng quan tất cả các giao dịch mượn/trả."

**Thao tác:**
1. Hiển thị danh sách phiếu mượn với các cột:
   - Mã phiếu (PM00001, PM00002...)
   - Độc giả
   - Nhân viên thủ thư
   - Ngày mượn
   - Số sách mượn
   - Trạng thái (Đang mượn/Đã trả/Quá hạn)
   
2. Filter: Chọn **Chỉ hiện phiếu quá hạn**
3. Kết quả: Danh sách phiếu đã quá hạn chưa trả

**Người thuyết trình:**
> "Thủ thư có thể lọc nhanh các phiếu cần xử lý ưu tiên như phiếu quá hạn, hoặc tìm kiếm theo mã phiếu, tên độc giả."

### Scene 8.2: Chi tiết phiếu mượn (1 phút)
**[Double-click vào một phiếu mượn]**

**Thao tác:**
1. Form chi tiết hiển thị:
   - **Thông tin chung:**
     - Mã phiếu: PM00003
     - Độc giả: TS. Trần Hữu Mạnh - DG00005
     - Nhân viên: Nguyễn Thị Thu Hương - NV00001
     - Ngày mượn: 20/09/2025
     - Ghi chú: Giảng viên mượn tham khảo ngắn hạn
   
   - **Danh sách sách mượn:**
     | Barcode | Tên sách | Hạn trả | Ngày trả | Tình trạng trả | Tiền phạt |
     |---------|----------|---------|----------|----------------|-----------|
     | UTC-S04-C01 | Thiết kế đường ô tô | 20/10/2025 | (Chưa trả) | - | - |
   
   - **Trạng thái:** Quá hạn 34 ngày

**Người thuyết trình:**
> "Form chi tiết phiếu mượn hiển thị đầy đủ thông tin từng cuốn sách, ngày trả thực tế, tiền phạt. Thủ thư có thể liên hệ độc giả để nhắc nhở trả sách."

---

## PHẦN 9: BÁO CÁO VÀ THỐNG KÊ (2 phút)

### Scene 9.1: Báo cáo Tồn kho (1 phút 30 giây)
**[Menu: Báo cáo → Báo cáo Tồn kho]**

**Người thuyết trình:**
> "Module Báo cáo Tồn kho giúp quản lý kho theo dõi tình trạng sách trong thư viện."

**Thao tác:**
1. Hiển thị báo cáo với các cột:
   - Mã sách
   - Tên sách
   - Tác giả
   - Thể loại
   - Tổng số bản sao
   - Số sách sẵn sàng
   - Số sách đang mượn
   - Số sách bảo trì
   - Số sách mất
   
2. Filter:
   - Chọn thể loại: **Giáo trình - CNTT**
   - Chọn trạng thái: **Chỉ hiện sách hết (0 bản sẵn sàng)**
   
3. Kết quả: Danh sách sách cần nhập thêm

**Người thuyết trình:**
> "Báo cáo này giúp quản lý kho:
> - Phát hiện sách hot đang hết để nhập thêm
> - Xem sách nào đang bảo trì cần sửa chữa
> - Theo dõi sách mất để xử lý bồi thường
> - Export sang Excel để báo cáo lãnh đạo (tính năng mở rộng)"

### Scene 9.2: Thống kê nâng cao (30 giây)
**[Quay lại Dashboard]**

**Người thuyết trình:**
> "Dashboard cung cấp các thống kê tổng quan giúp thư viện đưa ra quyết định:
> - Top 10 sách được mượn nhiều nhất
> - Thống kê mượn/trả theo tháng
> - Tỷ lệ sách quá hạn
> - Độc giả tích cực nhất
> 
> Em dự định mở rộng thêm biểu đồ trực quan bằng Chart control trong tương lai."

---

## PHẦN 10: TÍNH NĂNG KỸ THUẬT NÂNG CAO (2 phút)

### Scene 10.1: Computed Columns (30 giây)
**[Mở SQL Server Management Studio, chạy query]**

```sql
-- Xem mã tự động sinh
SELECT EmployeeId, EmployeeCode, FullName FROM Employee;
SELECT ReaderId, ReaderCode, FullName FROM Reader;
SELECT BookTitleId, BookCode, Name FROM BookTitle;
```

**Người thuyết trình:**
> "Hệ thống sử dụng Computed Columns để tự động sinh mã:
> - Nhân viên: NV00001, NV00002...
> - Độc giả: DG00001, DG00002...
> - Sách: S00001, S00002...
> - Phiếu mượn: PM00001, PM00002...
> 
> Công thức: CONCAT(Prefix, RIGHT('00000' + CAST(Id AS VARCHAR), 5))
> Ưu điểm: Không cần logic sinh mã trong code, CSDL tự xử lý."

### Scene 10.2: Triggers (1 phút)
**[Mở SSMS, xem code Trigger]**

```sql
-- Trigger kiểm tra sách sẵn sàng trước khi mượn
SELECT * FROM sys.triggers WHERE name = 'trg_CheckAvailableBeforeLoan';

-- Trigger cập nhật trạng thái sách khi trả
SELECT * FROM sys.triggers WHERE name = 'trg_UpdateBookStatusOnReturn';
```

**Người thuyết trình:**
> "Hệ thống sử dụng 2 Trigger quan trọng:
> 
> 1. **trg_CheckAvailableBeforeLoan**: Chạy BEFORE INSERT vào LoanDetail
>    - Kiểm tra sách có đang 'Sẵn sàng' không
>    - Nếu không → ROLLBACK và báo lỗi
>    - Nếu có → Chuyển sang 'Đang mượn'
> 
> 2. **trg_UpdateBookStatusOnReturn**: Chạy AFTER UPDATE LoanDetail (khi set ActualReturnDate)
>    - Đọc ReturnConditionId
>    - Nếu = 6 (Mất) → Chuyển sang 'Đã mất'
>    - Nếu = 5 (Rách nát) → Chuyển sang 'Bảo trì'
>    - Còn lại → Chuyển về 'Sẵn sàng'
> 
> Trigger đảm bảo tính toàn vẹn dữ liệu ở tầng CSDL, không phụ thuộc vào code."

### Scene 10.3: Stored Procedure với TVP (30 giây)
**[Xem code Stored Procedure]**

```sql
-- Stored Procedure tạo phiếu mượn với nhiều sách
EXEC sp_help 'sp_CreateLoan';
EXEC sp_help 'udt_LoanItems'; -- Table-Valued Parameter Type
```

**Người thuyết trình:**
> "Stored Procedure sp_CreateLoan nhận vào Table-Valued Parameter để insert nhiều sách trong 1 transaction:
> 
> ```sql
> CREATE PROCEDURE sp_CreateLoan
>     @ReaderId INT,
>     @EmployeeId INT,
>     @LoanItemsList udt_LoanItems READONLY,
>     @Note NVARCHAR(500) = NULL
> ```
> 
> Ưu điểm:
> - Giảm số lần gọi DB (1 lần thay vì N lần)
> - Đảm bảo tính nguyên tử (Atomicity)
> - Tăng hiệu suất đáng kể khi mượn nhiều sách"

---

## PHẦN 11: BẢO MẬT VÀ PHÂN QUYỀN (1 phút)

### Scene 11.1: Mã hóa mật khẩu (30 giây)
**[Mở SSMS, xem bảng Account]**

```sql
SELECT Username, PasswordHash, PasswordSalt FROM Account WHERE Username = 'admin';
```

**Người thuyết trình:**
> "Hệ thống sử dụng SHA2-512 + Salt để bảo mật mật khẩu:
> 1. Mỗi tài khoản có Salt duy nhất (GUID)
> 2. PasswordHash = SHA2_512(Password + Salt)
> 3. Khi đăng nhập, hệ thống hash input và so sánh
> 
> Ưu điểm: Ngay cả Admin cũng không thể xem mật khẩu gốc, chống tấn công Rainbow Table."

### Scene 11.2: Phân quyền theo Role (30 giây)
**[Đăng xuất, đăng nhập lại với tài khoản Sinh viên]**

**Thao tác:**
1. Đăng nhập: `huy.pq.22` / `123`
2. Sau khi đăng nhập, menu bị hạn chế:
   - Chỉ xem được: Thông tin cá nhân, Lịch sử mượn trả
   - Không có quyền: Quản lý sách, Quản lý độc giả, Mượn/Trả sách

**Người thuyết trình:**
> "Hệ thống phân quyền theo 3 Role:
> - **Admin**: Toàn quyền (Quản lý nhân viên, tài khoản, cấu hình)
> - **Thủ thư**: Mượn/trả sách, quản lý độc giả
> - **Quản lý kho**: Nhập sách, quản lý kho, báo cáo
> 
> Độc giả (Sinh viên/Giảng viên) chỉ xem được thông tin cá nhân và lịch sử mượn trả."

---

## PHẦN 12: KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN (1 phút 30 giây)

### Scene 12.1: Tổng kết (45 giây)
**[Hiển thị slide tổng kết]**

**Người thuyết trình:**
> "Qua video demo, nhóm em đã giới thiệu Hệ thống Quản lý Thư viện với các điểm nổi bật:
> 
> **Về chức năng:**
> - Quản lý đầy đủ danh mục, sách, độc giả
> - Nghiệp vụ mượn/trả thông minh với tính toán tự động
> - Báo cáo và thống kê real-time
> 
> **Về kỹ thuật:**
> - Kiến trúc 3-layer chuẩn, dễ bảo trì
> - Sử dụng Computed Columns, Triggers, Stored Procedures
> - Mã hóa mật khẩu SHA2-512 + Salt
> - Table-Valued Parameters cho hiệu suất cao
> 
> **Về giao diện:**
> - Windows Forms thân thiện, dễ sử dụng
> - Hỗ trợ phím tắt F1/F2/F3
> - Real-time search và validation"

### Scene 12.2: Hướng phát triển (45 giây)
**[Hiển thị slide hướng phát triển]**

**Người thuyết trình:**
> "Trong tương lai, hệ thống có thể mở rộng thêm:
> 
> **Chức năng:**
> - Export báo cáo Excel/PDF
> - Gửi email/SMS nhắc nhở quá hạn tự động
> - Thống kê nâng cao với biểu đồ Chart
> - Đặt trước sách đang được mượn
> - Quản lý tài liệu điện tử (E-book)
> 
> **Công nghệ:**
> - Xây dựng API RESTful (.NET Web API)
> - Mobile App cho độc giả (Xamarin/MAUI)
> - Tích hợp máy quét vân tay
> - Chatbot hỗ trợ tra cứu sách
> - Cloud deployment (Azure/AWS)
> 
> **Bảo mật:**
> - Two-Factor Authentication (2FA)
> - Audit log chi tiết
> - Role-based Access Control (RBAC) nâng cao"

### Scene 12.3: Kết thúc (15 giây)
**[Hiển thị slide cảm ơn với thông tin nhóm]**

**Người thuyết trình:**
> "Em xin cảm ơn thầy/cô và các bạn đã theo dõi. Nhóm em rất mong nhận được góp ý để hoàn thiện hệ thống. Xin cảm ơn!"

---

## PHỤ LỤC: CHECKLIST CHUẨN BỊ TRƯỚC KHI QUAY VIDEO

### A. Chuẩn bị Dữ liệu
- [ ] Chạy lại script `db.sql` để tạo CSDL sạch
- [ ] Chạy lại script `sample_data.sql` để có dữ liệu mẫu UTC
- [ ] Kiểm tra các tài khoản đăng nhập hoạt động
- [ ] Tạo thêm một số giao dịch mượn/trả để có dữ liệu demo

### B. Chuẩn bị Môi trường
- [ ] Cài đặt SQL Server và đảm bảo đang chạy
- [ ] Build ứng dụng và test không có lỗi
- [ ] Chuẩn bị SQL Server Management Studio để demo Trigger/SP
- [ ] Đóng tất cả ứng dụng không cần thiết
- [ ] Tắt thông báo Windows (Focus Assist)
- [ ] Set độ phân giải màn hình 1920x1080 (hoặc 1280x720)

### C. Chuẩn bị Slide
- [ ] Slide giới thiệu (Tên đề tài, nhóm thực hiện)
- [ ] Slide tổng quan tính năng
- [ ] Slide kiến trúc hệ thống (sơ đồ 3-layer)
- [ ] Slide tổng kết
- [ ] Slide hướng phát triển
- [ ] Slide cảm ơn

### D. Phần mềm quay phim
- [ ] OBS Studio hoặc Camtasia
- [ ] Microphone chất lượng tốt
- [ ] Test âm thanh trước khi quay
- [ ] Set recording quality: 1080p, 30fps

### E. Kịch bản chi tiết
- [ ] In kịch bản này ra giấy để tham khảo
- [ ] Luyện tập trước ít nhất 2-3 lần
- [ ] Chuẩn bị nước uống cho người thuyết trình
- [ ] Phân công rõ ai nói phần nào (nếu quay nhóm)

### F. Dữ liệu demo cụ thể
**Tài khoản:**
- Thủ thư: `thu.huong` / `123`
- Admin: `admin` / `admin@123`
- Sinh viên: `huy.pq.22` / `123`

**Độc giả demo:**
- DG00003: Hoàng Tuấn Kiệt (SV CNTT)
- DG00001: Phạm Quang Huy (SV Công trình)

**Sách demo:**
- UTC-S06-C01: Clean Code (sách CNTT)
- UTC-S01-C03: Cơ học kết cấu (giáo trình)
- UTC-S04-C01: Thiết kế đường ô tô

---

## GHI CHÚ QUAN TRỌNG

### Các điểm cần nhấn mạnh trong video:
1. **Kiến trúc 3-layer** - Dễ bảo trì, mở rộng
2. **Computed Columns** - Mã tự động sinh
3. **Triggers** - Logic nghiệp vụ ở tầng DB
4. **Table-Valued Parameters** - Hiệu suất cao
5. **SHA2-512 + Salt** - Bảo mật tốt
6. **Real-time validation** - Trải nghiệm người dùng tốt

### Các lỗi cần tránh:
- ❌ Không click linh tinh khi đang demo
- ❌ Không nói quá nhanh, rõ ràng từng chữ
- ❌ Không để lộ thông tin nhạy cảm (connection string production)
- ❌ Không quên giải thích logic quan trọng
- ❌ Không bỏ qua các thông báo lỗi (nếu có)

### Mẹo quay video hiệu quả:
- ✅ Quay từng phần ngắn, sau đó ghép lại
- ✅ Zoom in khi cần chỉ chi tiết nhỏ
- ✅ Pause 2-3 giây sau mỗi thao tác để khán giả kịp theo dõi
- ✅ Sử dụng con trỏ chuột để highlight vùng quan trọng
- ✅ Nói chậm rãi, rõ ràng, tự tin
- ✅ Mỉm cười khi nói (giọng sẽ nghe tự nhiên hơn)

---

**Chúc nhóm quay video thành công!** 🎬📹

_Prepared by: Nhóm LTTQ-QLTV - UTC_  
_Version: 1.0_  
_Date: 2025_
