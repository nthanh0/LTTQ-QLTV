# KỊCH BẢN PHẦN 2 - ĐỖ VĂN ĐỨC
## Quản lý Danh mục, Sách và Độc giả
### Thời lượng: 6-7 phút

---

## GIỚI THIỆU NGƯỜI THUYẾT TRÌNH

**Họ và tên:** Đỗ Văn Đức  
**Vai trò:** Thiết kế chức năng các form - Quản lý Danh mục, Sách, Độc giả  
**Phần trình bày:** Quản lý Thể loại/Tác giả/NXB, Quản lý Sách (BookTitle & BookCopy), Quản lý Độc giả

---

## PHẦN 2.1: MỞ ĐẦU (15 giây)

**Đỗ Văn Đức:**
> "Cảm ơn bạn Thanh. Em là Đỗ Văn Đức, em sẽ tiếp tục demo các module quản lý dữ liệu của hệ thống, bao gồm: Quản lý Danh mục, Quản lý Sách, và Quản lý Độc giả."

**[Đảm bảo đang ở MainForm, đã đăng nhập với quyền Thủ thư hoặc Admin]**

---

## PHẦN 2.2: QUẢN LÝ DANH MỤC (2 phút 30 giây)

### Scene 1: Quản lý Thể loại sách (1 phút)
**[Click Menu: Danh mục → Thể loại sách]**

**Đỗ Văn Đức:**
> "Đầu tiên là module **Quản lý Thể loại sách** (CategoryManagementForm). Đây là form danh mục cơ bản nhất."

**Thao tác:**
1. Form hiển thị DataGridView với danh sách thể loại:
   - GT-CT: Giáo trình - Công trình
   - GT-CK: Giáo trình - Cơ khí
   - GT-DD: Giáo trình - Điện/Điện tử
   - GT-IT: Giáo trình - CNTT
   - TK-KT: Sách tham khảo Kỹ thuật
   - VH: Văn học - Giải trí

**Đỗ Văn Đức:**
> "Giao diện được thiết kế với các nút chức năng chuẩn: **Thêm mới**, **Sửa**, **Xóa**, **Làm mới**. Có thanh tìm kiếm real-time ở trên."

**Thao tác:**
2. Nhập vào ô tìm kiếm: `CNTT`
3. DataGridView tự động lọc hiển thị: "Giáo trình - CNTT"

**Đỗ Văn Đức:**
> "Tìm kiếm hoạt động real-time bằng cách bắt sự kiện TextChanged, gọi lại service để lọc dữ liệu."

**Thao tác:**
4. Click nút **Thêm mới**
5. Form CategoryDetailForm hiện ra
6. Nhập:
   - Mã thể loại: `GT-KT`
   - Tên thể loại: `Giáo trình - Kinh tế`
7. Click **Lưu**
8. MessageBox: "Thêm thể loại thành công!"
9. Quay lại form chính, thể loại mới xuất hiện trong danh sách

**Đỗ Văn Đức:**
> "Form chi tiết có validation:
> - Mã thể loại không được để trống, không được trùng
> - Tên thể loại không được để trống
> - Hiển thị thông báo lỗi màu đỏ nếu vi phạm
> 
> Khi lưu, hệ thống gọi `CategoryService.AddCategory()` ở tầng BLL, sau đó gọi xuống DAL để INSERT vào CSDL."

### Scene 2: Quản lý Tác giả (1 phút)
**[Click Menu: Danh mục → Tác giả]**

**Đỗ Văn Đức:**
> "Tiếp theo là module **Quản lý Tác giả** (AuthorManagementForm). Giao diện tương tự nhưng có thêm cột Ghi chú."

**Thao tác:**
1. Hiển thị danh sách tác giả:
   - GS.TS. Nguyễn Xuân Trục - Chuyên gia Đường bộ
   - PGS.TS. Phạm Duy Hữu - Chuyên gia Cầu hầm
   - Robert C. Martin - Tác giả CNTT
   - Nguyễn Nhật Ánh - Nhà văn

2. Nhập tìm kiếm: `Robert`
3. Kết quả: Robert C. Martin
4. Double-click vào dòng để xem chi tiết

**Đỗ Văn Đức:**
> "Form chi tiết tác giả (AuthorDetailForm) hiển thị:
> - Tên tác giả
> - Ghi chú
> - **Danh sách sách đã viết** (DataGridView con)
> 
> Ví dụ Robert C. Martin có sách 'Clean Code'. Thông tin này được lấy từ bảng liên kết `BookTitleAuthor` (quan hệ Many-to-Many)."

**Thao tác:**
5. Đóng form chi tiết

### Scene 3: Quản lý Nhà xuất bản và Khoa (30 giây)
**[Click Menu: Danh mục → Nhà xuất bản]**

**Đỗ Văn Đức:**
> "Module **Quản lý Nhà xuất bản** (PublisherManagementForm) tương tự, có thêm cột Địa chỉ."

**Thao tác:**
1. Hiển thị danh sách:
   - NXB Giao thông vận tải - 80B Trần Hưng Đạo, Hà Nội
   - NXB Xây dựng - 37 Lê Đại Hành, Hà Nội
   - NXB Khoa học và Kỹ thuật - 70 Trần Hưng Đạo, Hà Nội

**[Click Menu: Danh mục → Khoa/Phòng ban]**

**Đỗ Văn Đức:**
> "Module **Quản lý Khoa/Phòng ban** (DepartmentManagementForm) quản lý các đơn vị trong trường."

**Thao tác:**
2. Hiển thị danh sách:
   - Khoa Công trình
   - Khoa Cơ khí
   - Khoa Điện - Điện tử
   - Khoa Công nghệ thông tin
   - Khoa Kinh tế vận tải

**Đỗ Văn Đức:**
> "Thông tin Khoa được liên kết với Độc giả để phân loại theo đơn vị. Ví dụ sinh viên Khoa CNTT, giảng viên Khoa Công trình..."

---

## PHẦN 2.3: QUẢN LÝ SÁCH (2 phút 30 giây)

### Scene 4: Quản lý Đầu sách - BookTitle (1 phút 30 giây)
**[Click Menu: Sách → Quản lý Đầu sách]**

**Đỗ Văn Đức:**
> "Module **Quản lý Đầu sách** (BookManagementForm) là nơi quản lý thông tin chung về một đầu sách. Lưu ý: 1 đầu sách có thể có nhiều bản sao vật lý."

**Thao tác:**
1. Hiển thị DataGridView với các cột:
   - Mã sách (S00001, S00002...)
   - Tên sách
   - Tác giả
   - NXB
   - Năm XB
   - Số trang
   - Giá tiền
   - Thể loại

2. Nhập tìm kiếm: `Cơ học kết cấu`
3. Kết quả hiển thị:
   - S00001 - Cơ học kết cấu (Tập 1)
   - S00002 - Cơ học kết cấu (Tập 2)

4. Double-click vào "Cơ học kết cấu (Tập 1)"

**Đỗ Văn Đức:**
> "Form chi tiết **BookDetailForm** hiển thị đầy đủ thông tin:"

**Thao tác:**
5. Form hiển thị:
   - **Mã sách:** S00001 (tự động sinh, không cho sửa)
   - **Tên sách:** Cơ học kết cấu (Tập 1)
   - **Tác giả:** [CheckedListBox] ✓ Nguyễn Đình Thám
   - **NXB:** [ComboBox] NXB Xây dựng
   - **Năm XB:** 2020
   - **Số trang:** 350
   - **Giá tiền:** 85,000 VNĐ
   - **Thể loại:** [ComboBox] Giáo trình - Công trình

**Đỗ Văn Đức:**
> "Đặc biệt, một đầu sách có thể có **nhiều tác giả**. Em sử dụng CheckedListBox để chọn nhiều tác giả. Dữ liệu sẽ được lưu vào bảng liên kết `BookTitleAuthor`.
> 
> Mã sách S00001, S00002... được sinh tự động bằng Computed Column như bạn Thanh đã giới thiệu.
> 
> Khi nhấn **Lưu**, hệ thống:
> 1. Insert/Update vào bảng `BookTitle`
> 2. Delete các liên kết tác giả cũ trong `BookTitleAuthor`
> 3. Insert lại các tác giả mới được chọn
> 4. Tất cả trong 1 transaction để đảm bảo tính toàn vẹn"

**Thao tác:**
6. Đóng form chi tiết

### Scene 5: Quản lý Bản sao sách - BookCopy (1 phút)
**[Click Menu: Sách → Quản lý Kho sách (Bản sao)]**

**Đỗ Văn Đức:**
> "Module **Quản lý Bản sao sách** (BookCopyManagementForm) quản lý từng cuốn sách vật lý trong kho. Đây là phần quan trọng vì nghiệp vụ mượn/trả làm việc trực tiếp với bản sao, không phải đầu sách."

**Thao tác:**
1. Hiển thị DataGridView với các cột:
   - Barcode (UTC-S01-C01, UTC-S01-C02...)
   - Tên sách (từ BookTitle)
   - Trạng thái (Sẵn sàng/Đang mượn/Bảo trì/Đã mất)
   - Tình trạng (Mới/Tốt/Cũ/Hư hỏng nhẹ/Rách nát)
   - Vị trí (Kệ A1-T1, Kệ IT-GT...)
   - Ngày nhập kho

2. Filter theo trạng thái: Chọn **Sẵn sàng**
3. DataGridView chỉ hiển thị các sách có thể mượn

**Đỗ Văn Đức:**
> "Hệ thống phân biệt rõ 2 khái niệm:
> 
> **Trạng thái (BookStatus)**: Thể hiện sách có thể mượn không
> - Sẵn sàng: Có thể mượn
> - Đang mượn: Đang được độc giả mượn
> - Bảo trì: Đang sửa chữa, chưa cho mượn
> - Đã mất: Độc giả làm mất
> - Thanh lý: Sách quá cũ, loại khỏi kho
> 
> **Tình trạng (BookCondition)**: Thể hiện chất lượng vật lý
> - Mới: Sách mới nguyên
> - Tốt: Còn tốt, hơi cũ
> - Cũ: Ngả màu, sờn gáy
> - Hư hỏng nhẹ: Rách vài trang
> - Rách nát: Cần bảo trì
> - Mất: Không tìm thấy
> 
> Khi mượn/trả, **Trạng thái** tự động thay đổi bởi Trigger. **Tình trạng** do thủ thư đánh giá."

**Thao tác:**
4. Click nút **Thêm bản sao mới**
5. Form BookCopyDetailForm hiện ra
6. Nhập:
   - Chọn đầu sách: [ComboBox] Cơ học kết cấu (Tập 2)
   - Barcode: `UTC-S02-C11`
   - Vị trí: `Kệ A1-T2`
   - Trạng thái: [ComboBox] Sẵn sàng
   - Tình trạng: [ComboBox] Mới
   - Ngày nhập kho: (DateTimePicker) ngày hiện tại
7. Click **Lưu**
8. MessageBox: "Thêm bản sao thành công!"

**Đỗ Văn Đức:**
> "Như vậy chúng ta vừa nhập thêm 1 cuốn Cơ học kết cấu Tập 2 vào kho. Sách này đã sẵn sàng cho mượn."

---

## PHẦN 2.4: QUẢN LÝ ĐỘC GIẢ (1 phút 30 giây)

### Scene 6: Danh sách độc giả (45 giây)
**[Click Menu: Độc giả → Quản lý Độc giả]**

**Đỗ Văn Đức:**
> "Module **Quản lý Độc giả** (ReaderManagementForm) quản lý thông tin sinh viên, giảng viên, cán bộ có thẻ thư viện."

**Thao tác:**
1. Hiển thị DataGridView với các cột:
   - Mã độc giả (DG00001, DG00002...)
   - Họ tên
   - Giới tính
   - Ngày sinh
   - CMND/CCCD
   - Loại độc giả (Sinh viên/Giảng viên/Học viên cao học/CBCNV)
   - Khoa
   - Email

2. Nhập tìm kiếm: `Phạm Quang Huy`
3. Kết quả: DG00001 - Phạm Quang Huy - Sinh viên - Khoa Công trình

**Đỗ Văn Đức:**
> "Mã độc giả DG00001, DG00002... (DG = Độc Giả) cũng được sinh tự động bằng Computed Column.
> 
> Hệ thống hỗ trợ **ReaderPickerForm** - khi tìm kiếm trả về nhiều kết quả trùng tên (VD: 3 người tên 'Nguyễn Văn A'), form này sẽ hiện ra để thủ thư chọn đúng người."

### Scene 7: Chi tiết độc giả và lịch sử mượn (45 giây)
**[Double-click vào Phạm Quang Huy]**

**Đỗ Văn Đức:**
> "Form chi tiết độc giả **ReaderDetailForm** sử dụng TabControl với 2 tab."

**Thao tác:**
1. Tab **Thông tin cá nhân**:
   - Mã độc giả: DG00001 (không cho sửa)
   - Họ tên: Phạm Quang Huy
   - Giới tính: ○ Nam ○ Nữ (RadioButton)
   - Ngày sinh: 15/03/2004 (DateTimePicker)
   - CMND/CCCD: 001204000001
   - Loại độc giả: [ComboBox] Sinh viên
   - Khoa: [ComboBox] Khoa Công trình
   - Email: huy.pq.22@st.utc.edu.vn
   - Điện thoại: (có thể để trống)

2. Click tab **Lịch sử mượn/trả**

**Đỗ Văn Đức:**
> "Tab lịch sử hiển thị DataGridView với các giao dịch mượn/trả của độc giả này:"

**Thao tác:**
3. DataGridView hiển thị:
   | Mã phiếu | Ngày mượn | Hạn trả | Ngày trả thực tế | Trạng thái |
   |----------|-----------|---------|------------------|------------|
   | PM00001 | 15/09/2025 | 15/12/2025 | 20/10/2025 | Đã trả |
   | PM00004 | 25/10/2025 | 08/11/2025 | 23/11/2025 | Đã trả (Quá hạn) |

**Đỗ Văn Đức:**
> "Lịch sử mượn/trả giúp thủ thư:
> - Theo dõi hành vi của độc giả
> - Phát hiện trường hợp thường xuyên trả quá hạn
> - Phát hiện trường hợp thường xuyên làm hư hỏng sách
> - Quyết định có cho mượn tiếp không
> 
> Dữ liệu được lấy từ View `V_ReaderLoanHistory` để tối ưu hiệu suất."

**Thao tác:**
4. Đóng form chi tiết

---

## PHẦN 2.5: KẾT THÚC PHẦN 2 (30 giây)

**Đỗ Văn Đức:**
> "Em xin tóm tắt lại phần của mình:
> 
> **Quản lý Danh mục:**
> - Thể loại sách, Tác giả, NXB, Khoa/Phòng ban
> - Tìm kiếm real-time, validation đầy đủ
> - Form chi tiết với các control chuẩn
> 
> **Quản lý Sách:**
> - **BookTitle**: Thông tin chung, nhiều tác giả, mã tự động
> - **BookCopy**: Bản sao vật lý, barcode, phân biệt Trạng thái/Tình trạng
> - Trigger tự động cập nhật trạng thái khi mượn/trả
> 
> **Quản lý Độc giả:**
> - Mã tự động DG00001...
> - Phân loại theo loại độc giả và khoa
> - Lịch sử mượn/trả để theo dõi hành vi
> 
> Em xin chuyển phần demo tiếp theo cho bạn **Hoàng Phú Dũng** - sẽ giới thiệu nghiệp vụ mượn/trả sách và báo cáo. Xin cảm ơn!"

**[Chuyển mic/camera cho Hoàng Phú Dũng]**

---

## PHỤ LỤC: CHECKLIST CHO ĐỖ VĂN ĐỨC

### Chuẩn bị trước khi quay
- [ ] Đăng nhập sẵn với tài khoản Thủ thư hoặc Admin
- [ ] Test tất cả các form: Category, Author, Publisher, Department, BookManagement, BookCopyManagement, ReaderManagement
- [ ] Chuẩn bị dữ liệu demo:
  - Thể loại mới để thêm: GT-KT - Giáo trình Kinh tế
  - Bản sao sách mới: UTC-S02-C11
  - Tìm kiếm: "Cơ học kết cấu", "Robert", "Phạm Quang Huy"

### Slide cần chuẩn bị
- [ ] Không cần slide riêng, demo trực tiếp trên ứng dụng
- [ ] (Tùy chọn) Slide minh họa sự khác biệt giữa BookTitle và BookCopy
- [ ] (Tùy chọn) Slide minh họa sự khác biệt giữa Status và Condition

### Các điểm cần nhấn mạnh
1. ✅ Tìm kiếm real-time bằng TextChanged event
2. ✅ Validation đầy đủ trước khi lưu
3. ✅ CheckedListBox cho nhiều tác giả
4. ✅ Phân biệt rõ BookTitle (đầu sách) vs BookCopy (bản sao vật lý)
5. ✅ Phân biệt rõ Status (trạng thái) vs Condition (tình trạng)
6. ✅ Lịch sử mượn/trả để theo dõi hành vi độc giả

### Lưu ý khi demo
- ⚠️ Khi thêm mới, điền đầy đủ thông tin để tránh lỗi validation
- ⚠️ Giải thích rõ sự khác biệt giữa BookTitle và BookCopy
- ⚠️ Giải thích rõ Status vs Condition (dễ nhầm lẫn)
- ⚠️ Di chuyển con trỏ chuột để highlight các control quan trọng
- ⚠️ Pause sau mỗi thao tác để khán giả theo dõi

### Câu hỏi dự kiến từ giảng viên
**Q: Tại sao phải phân biệt BookTitle và BookCopy?**
> A: BookTitle là thông tin logic (VD: cuốn sách "Cơ học kết cấu"), BookCopy là cuốn sách vật lý (VD: 10 cuốn giống nhau). Khi mượn, độc giả mượn 1 trong 10 cuốn, không mượn "ý niệm" sách. Thiết kế này chuẩn theo mô hình thư viện thực tế.

**Q: Status và Condition khác nhau như thế nào?**
> A: 
> - **Status** (Trạng thái): Sách có sẵn sàng để mượn không? (Sẵn sàng/Đang mượn/Bảo trì) - Tự động đổi bởi Trigger
> - **Condition** (Tình trạng): Chất lượng vật lý ra sao? (Mới/Tốt/Cũ/Hư hỏng) - Do thủ thư đánh giá thủ công

**Q: Lịch sử mượn/trả có ý nghĩa gì?**
> A: Giúp thư viện:
> - Phát hiện độc giả "có vấn đề" (hay trả muộn, làm hỏng sách)
> - Thống kê sách nào được mượn nhiều
> - Quyết định có cho mượn tiếp không (VD: quá 3 lần trả muộn → cảnh cáo)

---

**Chúc Đỗ Văn Đức trình bày thành công! 📚**

_Thời lượng: 6-7 phút_  
_Phần tiếp theo: Hoàng Phú Dũng (Mượn/Trả sách & Báo cáo)_
