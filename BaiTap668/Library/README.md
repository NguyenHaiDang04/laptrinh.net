# Bài 6.6: Quản lý mượn trả sách thư viện

**Nguyễn Hải Đăng — 24810320310 — D19QTANM1**

## Cách chạy

Chạy [script CSDL](../Database/ScriptDB.sql), mở [BaiTap668.sln](../BaiTap668.sln), chọn **Library** làm Startup Project rồi nhấn F5. [Hướng dẫn môi trường và kiểm thử](../README.md).

## Chức năng

- Thêm, sửa, xóa, tìm đầu sách và độc giả.
- Kiểm tra hạn thẻ trước khi mượn. Lập phiếu nhiều sách và trừ số lượng còn.
- Lọc phiếu theo độc giả, Đang mượn/Đã trả/Quá hạn. Trả toàn bộ phiếu, cộng lại số sách, chặn trả hai lần.
- Dùng SqlDataReader đọc cảnh báo quá hạn và GROUP BY thống kê lượt mượn theo thể loại.

Các file chính: [LoanDto.cs](DTO/LoanDto.cs), [LibraryBus.cs](BUS/LibraryBus.cs), [LibraryDal.cs](DAL/LibraryDal.cs), [MainForm.cs](GUI/MainForm.cs). Các thao tác cập nhật dùng SqlParameter; mượn/trả dùng transaction.

## Năm ảnh chức năng

Phiếu mượn và bộ lọc:

![Phiếu mượn](../images/library/01_main_screen.png)

Quản lý đầu sách:

![Đầu sách](../images/library/02_crud_screen.png)

Lập phiếu nhiều sách:

![Lập phiếu](../images/library/03_transaction_screen.png)

Cảnh báo quá hạn:

![Quá hạn](../images/library/04_report_screen.png)

Thông báo từ chối thẻ hết hạn:

![Thẻ hết hạn](../images/library/05_error_handling.png)
