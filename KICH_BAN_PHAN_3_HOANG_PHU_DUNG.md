# KỊCH BẢN PHẦN 3 - HOÀNG PHÚ DŨNG
## Nghiệp vụ Mượn/Trả Sách và Báo cáo
### Thời lượng: 6-7 phút

---

## GIỚI THIỆU NGƯỜI THUYẾT TRÌNH

**Họ và tên:** Hoàng Phú Dũng  
**Vai trò:** Thiết kế chức năng các form - Mượn/Trả sách, Quản lý Phiếu mượn, Báo cáo  
**Phần trình bày:** Nghiệp vụ Mượn sách (F1), Trả sách (F2), Quản lý Phiếu mượn (F3), Báo cáo Tồn kho, Kết luận

---

## PHẦN 3.1: MỞ ĐẦU (15 giây)

**Hoàng Phú Dũng:**
> "Cảm ơn bạn Đức. Em là Hoàng Phú Dũng, em sẽ demo phần nghiệp vụ mượn/trả sách - chức năng cốt lõi nhất của hệ thống, cùng với các báo cáo và thống kê."

**[Đảm bảo đang ở MainForm, đăng nhập với quyền Thủ thư]**

---

## PHẦN 3.2: NGHIỆP VỤ MƯỢN SÁCH (2 phút 30 giây)

### Scene 1: Mở form Mượn sách (15 giây)
**[Nhấn phím F1 hoặc Menu: Giao dịch → Mượn sách]**

**Hoàng Phú Dũng:**
> "Chức năng Mượn sách là nghiệp vụ quan trọng nhất. Thủ thư có thể mở nhanh bằng phím tắt **F1**."

**Thao tác:**
1. BorrowBookForm hiển thị với 3 vùng chính:
   - **Vùng trên**: Tìm và chọn độc giả
   - **Vùng giữa**: Tìm và thêm sách vào giỏ
   - **Vùng dưới**: Danh sách sách đang mượn (DataGridView)

### Scene 2: Tìm kiếm độc giả (30 giây)
**[Focus vào ô Tìm độc giả]**

**Hoàng Phú Dũng:**
> "Bước đầu tiên là tìm độc giả. Em có thể tìm bằng mã độc giả hoặc tên."

**Thao tác:**
1. Nhập: `Hoàng Tuấn Kiệt` (hoặc `DG00003`)
2. Nhấn Enter hoặc click nút **Tìm**
3. Hệ thống hiển thị thông tin độc giả trong panel:
   ```
   Mã độc giả: DG00003
   Họ tên: Hoàng Tuấn Kiệt
   Loại: Sinh viên
   Khoa: Khoa Công nghệ thông tin
   Số sách đang mượn: 0/5
   ```

**Hoàng Phú Dũng:**
> "Hệ thống hiển thị rõ số sách đang mượn và giới hạn tối đa (**5 cuốn**). Nếu độc giả đã mượn đủ 5 cuốn, hệ thống sẽ chặn không cho mượn thêm và hiển thị thông báo cảnh báo màu đỏ."

### Scene 3: Thêm sách vào giỏ mượn (1 phút 15 giây)
**[Focus vào ô Tìm sách]**

**Hoàng Phú Dũng:**
> "Bước tiếp theo là thêm sách vào giỏ mượn. Em có thể tìm bằng barcode hoặc tên sách."

**Thao tác:**
1. Nhập barcode: `UTC-S06-C01` (Clean Code)
2. Nhấn Enter
3. Hệ thống hiển thị thông tin sách:
   ```
   Barcode: UTC-S06-C01
   Tên sách: Clean Code: A Handbook of Agile Software Craftsmanship
   Tác giả: Robert C. Martin
   Trạng thái: Sẵn sàng ✓ (màu xanh)
   ```

4. Panel bên phải cho phép cấu hình:
   - **Tình trạng lúc mượn**: [ComboBox] Chọn **Mới**
   - **Hạn trả**: [DateTimePicker] + nút "Cộng 14 ngày", "Cộng 30 ngày", "Cộng 90 ngày"
   
5. Click nút **Cộng 14 ngày** (2 tuần cho sách tham khảo)
6. Click **Thêm vào giỏ**
7. Sách xuất hiện trong DataGridView dưới:
   | Barcode | Tên sách | Hạn trả | Tình trạng lúc mượn |
   |---------|----------|---------|---------------------|
   | UTC-S06-C01 | Clean Code | (ngày hiện tại + 14 ngày) | Mới |

**Hoàng Phú Dũng:**
> "Hệ thống hỗ trợ quét mã vạch bằng **máy scanner**. Thủ thư chỉ cần quét barcode, nhấn Enter, chọn hạn trả, và thêm vào giỏ. Rất nhanh!"

**Thao tác:**
8. Tiếp tục thêm sách thứ 2:
   - Nhập: `Cơ học kết cấu`
   - Hệ thống hiển thị danh sách kết quả tìm kiếm
   - Chọn `UTC-S01-C03` (Cơ học kết cấu Tập 1)
   - Tình trạng mượn: **Tốt**
   - Hạn trả: Click **Cộng 90 ngày** (3 tháng cho giáo trình)
   - Click **Thêm vào giỏ**

9. Giỏ mượn hiện có 2 cuốn

**Hoàng Phú Dũng:**
> "Nếu sách đang được mượn bởi người khác, hệ thống sẽ hiển thị trạng thái 'Đang mượn' màu đỏ và **chặn** không cho thêm vào giỏ. Điều này ngăn chặn lỗi **Double Booking**."

### Scene 4: Xác nhận mượn (30 giây)
**[Giỏ mượn hiện có 2 cuốn]**

**Hoàng Phú Dũng:**
> "Sau khi thêm đủ sách, thủ thư kiểm tra lại và xác nhận mượn."

**Thao tác:**
1. Kiểm tra lại DataGridView:
   - Clean Code - Hạn: (ngày + 14 ngày)
   - Cơ học kết cấu - Hạn: (ngày + 90 ngày)

2. Nhập ghi chú (tùy chọn): `Sinh viên mượn sách phục vụ đồ án môn học`
3. Click nút **Xác nhận mượn** (màu xanh lá, icon ✓)
4. Hệ thống xử lý:
   - Loading indicator xuất hiện
   - Gọi Stored Procedure `sp_CreateLoan` với Table-Valued Parameter
   - Trigger `trg_CheckAvailableBeforeLoan` tự động chạy

5. MessageBox thành công:
   ```
   ✓ Mượn sách thành công!
   Mã phiếu: PM00XXX
   Độc giả: Hoàng Tuấn Kiệt - DG00003
   Số sách: 2 cuốn
   
   [In phiếu mượn] [Đóng]
   ```

**Hoàng Phú Dũng:**
> "Sau khi xác nhận, hệ thống:
> 1. Gọi Stored Procedure `sp_CreateLoan` với **Table-Valued Parameter** để insert toàn bộ 2 cuốn sách trong **1 transaction** duy nhất
> 2. Trigger `trg_CheckAvailableBeforeLoan` tự động:
>    - Kiểm tra sách có 'Sẵn sàng' không
>    - Chuyển trạng thái từ 'Sẵn sàng' sang 'Đang mượn'
> 3. Sinh mã phiếu mượn tự động: PM00001, PM00002...
> 4. Lưu thông tin độc giả, nhân viên thủ thư, ngày mượn
> 
> Form tự động reset để sẵn sàng cho giao dịch tiếp theo."

---

## PHẦN 3.3: NGHIỆP VỤ TRẢ SÁCH (2 phút 30 giây)

### Scene 5: Mở form Trả sách (15 giây)
**[Nhấn phím F2 hoặc Menu: Giao dịch → Trả sách]**

**Hoàng Phú Dũng:**
> "Tiếp theo là nghiệp vụ Trả sách, mở bằng phím tắt **F2**. Đây là module **thông minh** với nhiều tính năng tự động."

### Scene 6: Trả sách bình thường (1 phút)
**[Focus vào ô Tìm sách]**

**Hoàng Phú Dũng:**
> "Thủ thư quét barcode sách cần trả, hệ thống tự động load toàn bộ thông tin."

**Thao tác:**
1. Nhập barcode: `UTC-S06-C01` (Clean Code vừa mượn)
2. Nhấn Enter
3. Hệ thống **tự động** load đầy đủ thông tin:
   
   **Thông tin sách:**
   ```
   Barcode: UTC-S06-C01
   Tên sách: Clean Code: A Handbook of Agile Software Craftsmanship
   Tác giả: Robert C. Martin
   ```
   
   **Thông tin phiếu mượn:**
   ```
   Mã phiếu: PM00XXX
   Độc giả: Hoàng Tuấn Kiệt - DG00003
   Ngày mượn: (ngày mượn)
   Hạn trả: (ngày mượn + 14 ngày)
   Tình trạng lúc mượn: Mới
   ```
   
   **Tính toán tự động:**
   ```
   Số ngày mượn: 2 ngày
   Quá hạn: 0 ngày (màu xanh)
   Tiền phạt quá hạn: 0 VNĐ
   ```

**Hoàng Phú Dũng:**
> "Đặc biệt, hệ thống **tự động tính tiền phạt** quá hạn theo công thức:
> 
> **Tiền phạt = Số ngày quá hạn × 5,000 VNĐ/ngày**
> 
> Ví dụ: Quá hạn 3 ngày = 15,000 VNĐ, Quá hạn 10 ngày = 50,000 VNĐ."

**Thao tác:**
4. Thủ thư đánh giá tình trạng sách:
   - Chọn **Tình trạng lúc trả**: [ComboBox] Chọn **Tốt** (sách còn tốt)
5. Tiền phạt hiển thị: **0 VNĐ** (không quá hạn, không hư hỏng)
6. Click **Xác nhận trả**
7. MessageBox: "✓ Trả sách thành công!"

**Hoàng Phú Dũng:**
> "Khi trả sách, Trigger `trg_UpdateBookStatusOnReturn` tự động:
> - Cập nhật `ActualReturnDate` = ngày hiện tại
> - Chuyển trạng thái sách từ 'Đang mượn' về 'Sẵn sàng'
> - Lưu tình trạng sách lúc trả để theo dõi
> 
> Sách này đã sẵn sàng cho độc giả khác mượn!"

### Scene 7: Trả sách có vấn đề - Quá hạn và Hư hỏng (1 phút 15 giây)
**[Tìm sách khác để demo trường hợp phức tạp]**

**Hoàng Phú Dũng:**
> "Bây giờ em sẽ demo trường hợp trả sách **quá hạn** và **hư hỏng**."

**Thao tác:**
1. Nhập barcode: `UTC-S04-C01` (Thiết kế đường ô tô - Đang được GV Mạnh mượn)
2. Hệ thống hiển thị:
   ```
   Độc giả: TS. Trần Hữu Mạnh - DG00005
   Ngày mượn: 20/09/2025
   Hạn trả: 20/10/2025
   Ngày hiện tại: 23/11/2025
   
   >>> Quá hạn: 34 ngày (màu đỏ, cảnh báo!)
   >>> Tiền phạt quá hạn: 170,000 VNĐ (34 × 5,000)
   ```

**Hoàng Phú Dũng:**
> "Hệ thống tự động phát hiện quá hạn 34 ngày và tính tiền phạt **170,000 VNĐ**."

**Thao tác:**
3. Thủ thư kiểm tra sách, phát hiện bị rách:
   - Chọn **Tình trạng lúc trả**: [ComboBox] Chọn **Hư hỏng nhẹ**
4. Hệ thống **tự động cộng thêm** phạt hư hỏng:
   ```
   Tiền phạt quá hạn: 170,000 VNĐ
   Phạt hư hỏng sách:  30,000 VNĐ
   =====================================
   TỔNG TIỀN PHẠT:    200,000 VNĐ (màu đỏ, bold)
   ```

5. Nhập ghi chú: `Sách bị rách bìa sau, mất 2 trang. Cần bảo trì.`
6. Click **Xác nhận trả**
7. MessageBox cảnh báo:
   ```
   ⚠ Trả sách thành công!
   Tổng tiền phạt: 200,000 VNĐ
   
   Sách bị hư hỏng nhẹ, đã chuyển sang trạng thái "Bảo trì".
   Sách này sẽ không thể mượn cho đến khi được sửa chữa.
   ```

**Hoàng Phú Dũng:**
> "Logic thông minh của Trigger `trg_UpdateBookStatusOnReturn`:
> 
> **Dựa vào ReturnConditionId (Tình trạng lúc trả):**
> - Nếu = 6 (Mất) → Chuyển trạng thái sang **'Đã mất'**
> - Nếu = 5 (Rách nát/Hư nặng) hoặc 4 (Hư hỏng nhẹ) → Chuyển sang **'Bảo trì'**
> - Các trường hợp khác (Mới/Tốt/Cũ) → Chuyển về **'Sẵn sàng'**
> 
> Điều này đảm bảo:
> - Sách hư hỏng **không bị cho mượn tiếp**, tránh tình trạng xấu đi
> - Quản lý kho biết sách nào cần sửa chữa
> - Sách mất được đánh dấu để xử lý bồi thường"

---

## PHẦN 3.4: QUẢN LÝ PHIẾU MƯỢN (1 phút)

### Scene 8: Danh sách phiếu mượn (45 giây)
**[Nhấn F3 hoặc Menu: Giao dịch → Quản lý Phiếu mượn]**

**Hoàng Phú Dũng:**
> "Module Quản lý Phiếu mượn cho phép thủ thư xem tổng quan tất cả giao dịch."

**Thao tác:**
1. Hiển thị DataGridView với các cột:
   - Mã phiếu (PM00001, PM00002...)
   - Độc giả
   - Nhân viên thủ thư
   - Ngày mượn
   - Số sách mượn
   - Trạng thái (Đang mượn/Đã trả/Quá hạn)

2. Toolbar có filter nhanh:
   - ☑ Chỉ hiện phiếu quá hạn
   - ☑ Chỉ hiện phiếu đang mượn
   - Tìm kiếm theo mã phiếu, tên độc giả

3. Check vào ☑ **Chỉ hiện phiếu quá hạn**
4. DataGridView lọc hiển thị các phiếu màu đỏ (quá hạn)

**Hoàng Phú Dũng:**
> "Tính năng này giúp thủ thư:
> - Xem danh sách độc giả cần nhắc nhở trả sách
> - Liên hệ gửi email/SMS nhắc nhở
> - Xử lý các phiếu ưu tiên"

### Scene 9: Chi tiết phiếu mượn (15 giây)
**[Double-click vào một phiếu quá hạn]**

**Thao tác:**
1. Form chi tiết hiển thị:
   - **Thông tin chung:** Mã phiếu, Độc giả, Nhân viên, Ngày mượn, Ghi chú
   - **Danh sách sách:** DataGridView với các cuốn đã mượn
     | Barcode | Tên sách | Hạn trả | Ngày trả | Tình trạng trả | Tiền phạt |
     |---------|----------|---------|----------|----------------|-----------|
     | UTC-S04-C01 | Thiết kế đường ô tô | 20/10/2025 | (Chưa trả) | - | - |
   - **Trạng thái:** Quá hạn 34 ngày (màu đỏ)

**Hoàng Phú Dũng:**
> "Form chi tiết giúp thủ thư xem rõ từng cuốn sách, đã trả chưa, tiền phạt bao nhiêu."

---

## PHẦN 3.5: BÁO CÁO VÀ THỐNG KÊ (1 phút)

### Scene 10: Báo cáo Tồn kho (1 phút)
**[Menu: Báo cáo → Báo cáo Tồn kho]**

**Hoàng Phú Dũng:**
> "Cuối cùng là module Báo cáo Tồn kho giúp quản lý kho theo dõi sách."

**Thao tác:**
1. Hiển thị DataGridView với các cột:
   - Mã sách
   - Tên sách
   - Tác giả
   - Thể loại
   - **Tổng số bản sao**
   - **Số sách sẵn sàng** (có thể mượn)
   - **Số sách đang mượn**
   - **Số sách bảo trì**
   - **Số sách mất**

2. Toolbar filter:
   - Chọn thể loại: [ComboBox] **Giáo trình - CNTT**
   - ☑ Chỉ hiện sách hết (0 bản sẵn sàng)

3. Kết quả: Danh sách sách CNTT đang hết, cần nhập thêm

**Hoàng Phú Dũng:**
> "Báo cáo này giúp quản lý kho:
> - Phát hiện sách **hot** đang hết để nhập thêm
> - Xem sách nào đang bảo trì cần sửa chữa
> - Theo dõi sách mất để xử lý bồi thường
> - Export sang Excel để báo cáo lãnh đạo (tính năng mở rộng)
> 
> Dữ liệu được lấy từ View `V_BookCopyInventory` để tối ưu hiệu suất truy vấn."

**Thao tác:**
4. (Nếu có thời gian) Quay lại Dashboard, chỉ vào các thống kê:
   - Top 10 sách được mượn nhiều nhất
   - Biểu đồ tròn phân bố thể loại (nếu có)

---

## PHẦN 3.6: KẾT LUẬN (1 phút 30 giây)

### Scene 11: Tổng kết toàn bộ dự án (1 phút)
**[Hiển thị slide tổng kết hoặc quay lại Dashboard]**

**Hoàng Phú Dũng:**
> "Qua video demo, nhóm em đã giới thiệu **Hệ thống Quản lý Thư viện** với đầy đủ các chức năng:
> 
> **PHẦN 1 - Vũ Nhật Thanh đã trình bày:**
> - Kiến trúc 3-Layer chuẩn
> - Kỹ thuật CSDL nâng cao: Computed Columns, Triggers, Stored Procedure với TVP
> - Bảo mật SHA2-512 + Salt, Phân quyền Role-Based
> 
> **PHẦN 2 - Đỗ Văn Đức đã trình bày:**
> - Quản lý Danh mục: Thể loại, Tác giả, NXB, Khoa
> - Quản lý Sách: BookTitle (đầu sách) và BookCopy (bản sao vật lý)
> - Quản lý Độc giả: Mã tự động, lịch sử mượn/trả
> 
> **PHẦN 3 - Em đã trình bày:**
> - Nghiệp vụ Mượn sách: Phím tắt F1, giỏ mượn, chặn Double Booking
> - Nghiệp vụ Trả sách: Phím tắt F2, tính phạt tự động, xử lý hư hỏng thông minh
> - Quản lý Phiếu mượn: Lọc quá hạn, chi tiết phiếu
> - Báo cáo Tồn kho: Theo dõi sách cần nhập, bảo trì, mất"

**Hoàng Phú Dũng:**
> "**Những điểm nổi bật:**
> 
> 1. **Giao diện thân thiện:** Windows Forms đơn giản, dễ sử dụng, phím tắt F1/F2/F3
> 2. **Nghiệp vụ thông minh:** Tính phạt tự động, Trigger cập nhật trạng thái, chặn Double Booking
> 3. **Hiệu suất cao:** Table-Valued Parameter, Views, Indexes
> 4. **Bảo mật tốt:** SHA2-512 + Salt, phân quyền rõ ràng
> 5. **Dữ liệu thực tế:** Sách chuyên ngành GTVT, độc giả sinh viên/giảng viên UTC"

### Scene 12: Hướng phát triển (30 giây)
**[Hiển thị slide hướng phát triển]**

**Hoàng Phú Dũng:**
> "Trong tương lai, hệ thống có thể mở rộng thêm:
> 
> **Chức năng:**
> - Export báo cáo Excel/PDF bằng EPPlus hoặc iTextSharp
> - Gửi email/SMS nhắc nhở quá hạn tự động bằng Quartz.NET Scheduler
> - Thống kê nâng cao với biểu đồ Chart (Line, Bar, Pie)
> - Đặt trước sách đang được mượn (Reservation Queue)
> - Quản lý tài liệu điện tử E-book (PDF, EPUB)
> 
> **Công nghệ:**
> - Xây dựng RESTful API bằng ASP.NET Core Web API
> - Mobile App cho độc giả: Xamarin hoặc .NET MAUI
> - Tích hợp máy quét vân tay cho bảo mật cao
> - AI Chatbot hỗ trợ tra cứu sách
> - Cloud deployment: Azure App Service hoặc AWS
> 
> **Bảo mật:**
> - Two-Factor Authentication (2FA) qua SMS/Email
> - Audit Log chi tiết: Ai làm gì, khi nào
> - RBAC nâng cao: Permission-based thay vì Role-based"

### Scene 13: Kết thúc (15 giây)
**[Cả 3 người cùng xuất hiện hoặc hiển thị slide cảm ơn]**

**Hoàng Phú Dũng (hoặc cả 3 người cùng nói):**
> "Trên đây là toàn bộ demo của nhóm em. Em xin cảm ơn thầy/cô và các bạn đã theo dõi. Nhóm em rất mong nhận được góp ý từ thầy/cô để hoàn thiện hệ thống hơn nữa. Xin cảm ơn!"

**[Slide cảm ơn với thông tin:]**
```
🎓 NHÓM THỰC HIỆN 🎓

Vũ Nhật Thanh - Thiết kế CSDL, GUI
Đỗ Văn Đức - Quản lý Danh mục & Sách
Hoàng Phú Dũng - Mượn/Trả & Báo cáo

Giảng viên hướng dẫn: [Tên giảng viên]
Đại học Giao thông Vận tải
Môn: Lập trình trực quan
Năm học: 2024-2025

Xin cảm ơn! 🙏
```

---

## PHỤ LỤC: CHECKLIST CHO HOÀNG PHÚ DŨNG

### Chuẩn bị trước khi quay
- [ ] Tạo sẵn giao dịch mượn để có dữ liệu trả sách demo
- [ ] Chuẩn bị 1 phiếu mượn quá hạn (sửa ngày trong DB để demo)
- [ ] Test BorrowBookForm với nhiều trường hợp:
  - Độc giả đã mượn 5 cuốn (để demo chặn)
  - Sách đang được mượn (để demo chặn Double Booking)
  - Sách sẵn sàng (để demo bình thường)
- [ ] Test ReturnBookForm với:
  - Trả đúng hạn, sách tốt (0 đồng phạt)
  - Trả quá hạn + hư hỏng (demo tính phạt)

### Dữ liệu demo cụ thể
**Mượn sách:**
- Độc giả: DG00003 - Hoàng Tuấn Kiệt
- Sách 1: UTC-S06-C01 - Clean Code - Hạn 14 ngày
- Sách 2: UTC-S01-C03 - Cơ học kết cấu - Hạn 90 ngày

**Trả sách:**
- Trả bình thường: UTC-S06-C01 - Đúng hạn - Tốt
- Trả có vấn đề: UTC-S04-C01 - Quá hạn 34 ngày - Hư hỏng nhẹ

### Slide cần chuẩn bị
- [ ] Slide tổng kết toàn bộ dự án (3 phần)
- [ ] Slide hướng phát triển (Chức năng, Công nghệ, Bảo mật)
- [ ] Slide cảm ơn (Tên nhóm, giảng viên, logo UTC)

### Các điểm cần nhấn mạnh
1. ✅ Phím tắt F1/F2/F3 cho thao tác nhanh
2. ✅ Tính phạt quá hạn tự động (5,000 VNĐ/ngày)
3. ✅ Chặn Double Booking (2 người cùng mượn 1 sách)
4. ✅ Trigger cập nhật trạng thái thông minh (Sẵn sàng/Đang mượn/Bảo trì)
5. ✅ Table-Valued Parameter cho hiệu suất cao
6. ✅ Báo cáo tồn kho giúp phát hiện sách cần nhập

### Lưu ý khi demo
- ⚠️ Đọc rõ số tiền phạt để khán giả nghe rõ
- ⚠️ Giải thích rõ logic Trigger khi trả sách (Mất → Đã mất, Hư hỏng → Bảo trì)
- ⚠️ Demo chậm rãi, pause sau mỗi bước để khán giả theo dõi
- ⚠️ Highlight các thông báo quan trọng (tiền phạt, trạng thái)
- ⚠️ Khi kết luận, nói rõ đóng góp của từng thành viên

### Câu hỏi dự kiến từ giảng viên
**Q: Tại sao phải dùng Table-Valued Parameter thay vì INSERT nhiều lần?**
> A: TVP giúp:
> - Gọi DB 1 lần thay vì N lần → Giảm network overhead
> - Tất cả INSERT trong 1 transaction → Đảm bảo tính nguyên tử
> - Hiệu suất cao hơn 3-5 lần so với INSERT từng dòng

**Q: Nếu 2 thủ thư cùng mượn 1 cuốn sách cùng lúc thì sao?**
> A: Trigger `trg_CheckAvailableBeforeLoan` có cơ chế **row-level locking**:
> - Transaction 1 lock sách khi INSERT vào LoanDetail
> - Transaction 2 phải chờ Transaction 1 commit
> - Khi Transaction 2 kiểm tra, sách đã là 'Đang mượn' → ROLLBACK
> - SQL Server đảm bảo isolation level ngăn race condition

**Q: Công thức tính tiền phạt có hợp lý không?**
> A: 5,000 VNĐ/ngày là mức trung bình của các thư viện ĐH Việt Nam. Hệ thống có thể cấu hình linh hoạt trong bảng `Settings` (tính năng mở rộng).

---

**Chúc Hoàng Phú Dũng trình bày thành công! 🎬**

_Thời lượng: 6-7 phút_  
_Tổng thời lượng video: 18-21 phút (3 phần)_
