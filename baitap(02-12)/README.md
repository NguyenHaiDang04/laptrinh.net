# BÁO CÁO BÀI TẬP 6.6, 6.7 VÀ 6.8

- **Họ tên:** Nguyễn Hải Đăng
- **Mã sinh viên:** 24810320310
- **Lớp:** D19QTANM1
- **Môn học:** Lập trình .NET
- **Repository:** [NguyenHaiDang04/laptrinh.net](https://github.com/NguyenHaiDang04/laptrinh.net)

## 1. Nội dung bài làm

| Bài | Chương trình | Mã nguồn và 5 ảnh chức năng |
|---|---|---|
| 6.6 | Quản lý mượn trả sách thư viện | [Library](Library/README.md) |
| 6.7 | Quản lý phòng khám và kê đơn thuốc | [Clinic](Clinic/README.md) |
| 6.8 | Quản lý bàn bida và dịch vụ | [Billiards](Billiards/README.md) |

Ba chương trình dùng C# WinForms, .NET Framework 4.8, ADO.NET và SQL Server. Giao diện gồm các tab, ô nhập, nút bấm và DataGridView. Không cần cài gói NuGet.

## 2. Cấu trúc và cách xử lý

~~~text
baitap(02-12)/
├── BaiTap668.sln
├── Database/ScriptDB.sql
├── Library/       DTO/ DAL/ BUS/ GUI/ Program.cs App.config
├── Clinic/        DTO/ DAL/ BUS/ GUI/ Program.cs App.config
├── Billiards/     DTO/ DAL/ BUS/ GUI/ Program.cs App.config
├── Shared/        các hàm kết nối, nhập danh mục và hiển thị dùng chung
├── Verification/  chương trình kiểm tra
├── images/        mỗi bài 5 ảnh và nhật ký kết quả
├── Verify.ps1
└── README.md
~~~

- **DTO:** dữ liệu phiếu mượn, hồ sơ, đơn thuốc và lượt chơi.
- **GUI:** lấy dữ liệu trên form, gọi BUS và nạp kết quả lên bảng.
- **BUS:** kiểm tra trường bắt buộc, số lượng, ngày, điện thoại và nghiệp vụ.
- **DAL:** truy vấn SQL có tham số, thực hiện SqlTransaction.
- **Shared:** dùng lại phần kết nối và form nhập danh mục giữa ba bài. CatalogPanel gọi BUS, BUS gọi DAL; tên bảng/cột được định nghĩa cố định trong code.

Các form có MainForm.cs, MainForm.Designer.cs và MainForm.resx. Các tab nghiệp vụ có thể mở bằng View Designer. Vùng nhập danh mục được tạo bằng các control WinForms trong CatalogPanel khi chạy chương trình.

## 3. Hướng dẫn chạy

1. Máy cần Windows, Visual Studio có **.NET desktop development**, **.NET Framework 4.8 Developer Pack** và SQL Server Express LocalDB.
2. Tải và giải nén toàn bộ thư mục bài, gồm cả Shared và Database.
3. Mở SSMS, kết nối **(localdb)\MSSQLLocalDB**, chạy [Database/ScriptDB.sql](Database/ScriptDB.sql). Script tạo LibraryDB, ClinicDB, BilliardsDB và dữ liệu mẫu; không xóa dữ liệu cũ.
4. Mở [BaiTap668.sln](BaiTap668.sln).
5. Bấm phải project **Library**, **Clinic** hoặc **Billiards** → **Set as Startup Project**.
6. Chọn **Build Solution**, sau đó nhấn **F5**.
7. Khi đổi sang bài khác, chọn lại Startup Project tương ứng. Shared là thư viện dùng chung, Verification dùng để kiểm tra.

Nếu dùng SQL Server khác, sửa Data Source trong App.config của project cần chạy, ví dụ **.\SQLEXPRESS**, rồi build lại. Chương trình chưa có đăng nhập vì đề ba bài không yêu cầu chức năng này.

## 4. Đối chiếu yêu cầu đề

| Bài | Yêu cầu | Phần đã thực hiện |
|---|---|---|
| 6.6 | Bốn bảng theo đề | DocGia, DauSach, PhieuMuon, ChiTietMuon |
| 6.6 | CRUD đầu sách, độc giả qua các tầng | Tab quản lý đầu sách/độc giả, kiểm tra số lượng nguyên, tên và email |
| 6.6 | Kiểm tra hạn thẻ khi mượn | So sánh NgayHetHanThe với GETDATE trong transaction; ngày trên form dùng DateTimePicker |
| 6.6 | Mượn, lọc theo độc giả và trạng thái, trả sách | Tạo phiếu nhiều đầu sách, trừ sách; UPDATE trạng thái trả và cộng lại tồn trong cùng transaction; chặn trả trùng |
| 6.6 | Quá hạn và thống kê | SqlDataReader đọc phiếu chưa trả đã quá hạn; GROUP BY thể loại |
| 6.7 | Năm bảng theo đề | BenhNhan, HoSoKham, Thuoc, DonThuoc, ChiTietDonThuoc |
| 6.7 | Tra cứu điện thoại, tiếp nhận và danh mục thuốc | SqlParameter cho điện thoại, tạo hồ sơ mới; thêm/sửa/xóa thuốc, cập nhật giá và tồn |
| 6.7 | Kê đơn và trừ kho bằng SqlTransaction | Tạo đơn, chi tiết, lưu chẩn đoán và trừ thuốc; thiếu một thuốc thì rollback toàn bộ |
| 6.7 | Tính tiền, thanh toán và hóa đơn | Tiền khám + tiền thuốc, chuyển Đã thanh toán, xem hóa đơn, xem trước/in và xuất TXT |
| 6.8 | Bốn bảng theo đề | BanBida, MenuDichVu, HoaDon, ChiTietHoaDon |
| 6.8 | Sơ đồ bàn và mở bàn | Button sinh từ SQL; xanh là Trống, cam là Đang chơi; mở bàn ghi GETDATE và tạo hóa đơn |
| 6.8 | DataTable và SqlDataAdapter | Nạp món lên lưới, thêm/tăng món, sửa trực tiếp số lượng rồi lưu dịch vụ |
| 6.8 | Tính giờ và thanh toán bằng SqlTransaction | Làm tròn lên block 15 phút, tính tiền, trừ tồn và trả bàn về Trống; lỗi thì rollback |
| 6.8 | Thuê gậy không trừ tồn | Bỏ chọn Trừ tồn kho khi thêm dịch vụ thuê; đồ ăn/nước uống chọn ô này |

Để giữ đúng giá tại thời điểm sử dụng, ChiTietDonThuoc có thêm DonGia, HoaDon có thêm GiaGio. MenuDichVu có thêm QuanLyTon để phân biệt hàng tiêu hao với dịch vụ thuê.

## 5. Thao tác thử nhanh

- **Thư viện:** chọn độc giả còn hạn → tab Lập phiếu mượn → chọn sách/số lượng → Thêm sách → Lưu phiếu. Quay lại Phiếu mượn để lọc và trả sách. Độc giả mẫu thứ hai đã hết hạn để thử lỗi.
- **Phòng khám:** nhập điện thoại → Tra cứu → nhập bệnh nhân mới nếu chưa có → Tạo hồ sơ. Sang Kê đơn chọn hồ sơ, nhập chẩn đoán, tiền khám, thuốc, số lượng và liều dùng → Lưu & Xuất đơn. Chọn đơn để thanh toán và xem hóa đơn.
- **Bida:** chọn bàn xanh → Mở bàn → chọn dịch vụ → Thêm/Tăng món → Lưu dịch vụ → Thanh toán. Khi đổi bàn, lưu các thay đổi trước hoặc xác nhận bỏ thay đổi chưa lưu.

Danh mục: bấm **Tạo mới** trước khi thêm. Muốn sửa thì chọn dòng cũ rồi bấm **Lưu**. Dữ liệu đã có chứng từ được khóa ngoại bảo vệ khi xóa.

## 6. Kiểm tra và kết quả

Bản ngày **02/12/2026** đã build cấu hình Release, chạy trên Windows với SQL Server LocalDB và đạt **59/59 kiểm tra**. Có đủ **15 ảnh**, mỗi bài 5 ảnh.

[Nhật ký kết quả thực tế](images/verification.txt).

Mở PowerShell tại thư mục repository và chạy:

~~~powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\baitap(02-12)\Verify.ps1"
~~~

Trên máy đang lưu bài, có thể chạy từ thư mục bất kỳ bằng đường dẫn đầy đủ:

~~~powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "D:\G\laptrinhnet\laptrinh.net\baitap(02-12)\Verify.ps1"
~~~

Script tự tìm MSBuild của Visual Studio, tạo instance LocalDB riêng và chạy script SQL hai lần. Sau khi kiểm tra, script dừng/xóa instance tạm và dọn dữ liệu thử. Kết quả nằm trong images/verification.txt; dòng cuối khi đạt là **PASS: 59 checks; SQL Server LocalDB + real WinForms.**

Bộ kiểm tra xác nhận CRUD, tham số SQL, hạn thẻ, lọc trạng thái, quá hạn, tồn kho, tổng tiền, rollback nhiều dòng, chặn thao tác trùng, giá lịch sử và DataTable. Các ảnh được chụp từ form đang chạy; ảnh lỗi hiển thị thông báo của trường hợp BUS đã từ chối. Chưa gửi lệnh in giấy hoặc kiểm tra trên máy thứ hai.

Xem ảnh và hướng dẫn riêng tại [Thư viện](Library/README.md), [Phòng khám](Clinic/README.md), [Bida](Billiards/README.md).

