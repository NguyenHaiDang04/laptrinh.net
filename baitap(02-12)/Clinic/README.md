# Bài 6.7: Quản lý phòng khám và kê đơn thuốc

**Nguyễn Hải Đăng — 24810320310 — D19QTANM1**

## Cách chạy

Chạy [script CSDL](../Database/ScriptDB.sql), mở [BaiTap668.sln](../BaiTap668.sln), chọn **Clinic** làm Startup Project rồi nhấn F5. [Hướng dẫn môi trường và kiểm thử](../README.md).

## Chức năng

- Tra cứu theo số điện thoại bằng SqlParameter, tiếp nhận bệnh nhân mới/cũ và tạo hồ sơ khám.
- Quản lý thuốc, sửa đơn giá và số lượng tồn. Nhập thêm bằng cách tăng số lượng tồn trong danh mục.
- Chọn hồ sơ, nhập chẩn đoán, tiền khám và thuốc kèm số lượng/liều dùng.
- Lưu đơn, chi tiết, trừ thuốc và chẩn đoán trong một SqlTransaction. Thiếu thuốc thì rollback cả đơn.
- Tính tiền khám + tiền thuốc, thanh toán, xem hóa đơn, xem trước/in và xuất TXT. Đơn giữ giá thuốc tại thời điểm kê.

Các file chính: [ClinicDtos.cs](DTO/ClinicDtos.cs), [ClinicBus.cs](BUS/ClinicBus.cs), [ClinicDal.cs](DAL/ClinicDal.cs), [MainForm.cs](GUI/MainForm.cs). Tên thuốc và liều dùng trong dữ liệu mẫu chỉ dùng minh họa bài học.

## Năm ảnh chức năng

Hồ sơ khám bệnh:

![Hồ sơ khám](../images/clinic/01_main_screen.png)

Quản lý thuốc:

![Thuốc](../images/clinic/02_crud_screen.png)

Kê đơn:

![Kê đơn](../images/clinic/03_transaction_screen.png)

Nội dung hóa đơn đã thanh toán:

![Hóa đơn](../images/clinic/04_report_screen.png)

Thông báo thiếu thuốc, giao dịch không lưu dở dang:

![Thiếu thuốc](../images/clinic/05_error_handling.png)
