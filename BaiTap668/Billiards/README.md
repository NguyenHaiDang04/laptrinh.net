# Bài 6.8: Quản lý bàn bida và dịch vụ

**Nguyễn Hải Đăng — 24810320310 — D19QTANM1**

## Cách chạy

Chạy [script CSDL](../Database/ScriptDB.sql), mở [BaiTap668.sln](../BaiTap668.sln), chọn **Billiards** làm Startup Project rồi nhấn F5. [Hướng dẫn môi trường và kiểm thử](../README.md).

## Chức năng

- Sinh các nút bàn từ CSDL: xanh là Trống, cam là Đang chơi.
- Mở bàn tạo hóa đơn, ghi giờ bắt đầu bằng GETDATE và đổi trạng thái bàn.
- SqlDataAdapter nạp dịch vụ vào DataTable. Thêm/tăng món hoặc sửa trực tiếp số lượng, sau đó Lưu dịch vụ.
- Tính giờ theo block 15 phút, làm tròn lên và tối thiểu một block. Ví dụ 31 phút là 3 block, tương đương 0,75 giờ.
- Thanh toán bằng SqlTransaction: lưu giờ kết thúc và tổng tiền, trừ tồn hàng tiêu hao, chuyển bàn về Trống. Lỗi thì rollback toàn bộ.
- Khi thêm dịch vụ thuê gậy, bỏ chọn **Trừ tồn kho**. Giá bàn và dịch vụ đã dùng được giữ theo thời điểm sử dụng.

Các file chính: [SessionDto.cs](DTO/SessionDto.cs), [BilliardsBus.cs](BUS/BilliardsBus.cs), [BilliardsDal.cs](DAL/BilliardsDal.cs), [MainForm.cs](GUI/MainForm.cs).

## Năm ảnh chức năng

Sơ đồ bàn:

![Sơ đồ bàn](../images/billiards/01_main_screen.png)

Quản lý dịch vụ:

![Dịch vụ](../images/billiards/02_crud_screen.png)

Tăng số lượng dịch vụ trên DataTable:

![Gọi dịch vụ](../images/billiards/03_transaction_screen.png)

Báo cáo hóa đơn đã thanh toán:

![Hóa đơn](../images/billiards/04_report_screen.png)

Thông báo thiếu tồn kho, bàn vẫn giữ trạng thái Đang chơi:

![Thiếu tồn kho](../images/billiards/05_error_handling.png)
