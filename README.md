<p align="center">
  <img src="WebTimViec/wwwroot/images/branding/logo-icon-512.png" width="72" height="72" alt="" />
</p>

<h1 align="center">ProfileViet</h1>

<p align="center">
  Website tạo, quản lý và chia sẻ hồ sơ tìm việc cho người lao động.
</p>

<p align="center">
  Đồ án chuyên ngành · ASP.NET Core MVC · .NET 10 · SQL Server
</p>

## Tính năng

### Người tìm việc

- Đăng ký, đăng nhập, cập nhật thông tin cá nhân và ảnh đại diện.
- Tạo hồ sơ với kinh nghiệm làm việc, kỹ năng, bằng cấp, chứng chỉ và ngành nghề mong muốn.
- Công khai bản cơ bản hoặc đầy đủ, chia sẻ liên kết và thu hồi công khai khi cần.

### Khách truy cập

- Xem hồ sơ công khai, lọc theo nhóm ngành và duyệt kết quả theo trang.

### Quản trị viên

- Quản lý nhóm ngành, ngành nghề, kỹ năng, bằng cấp và chứng chỉ. Tìm kiếm danh mục và lọc theo trạng thái.
- Quản lý trạng thái tài khoản người tìm việc.
- Xem số đăng ký theo tháng, năm và số hồ sơ theo nhóm ngành.

## Chạy trên máy cá nhân

### 1. Chuẩn bị

Cài **.NET 10 SDK** và **SQL Server**. Có thể dùng SQL Server Management Studio (SSMS) để chạy script.

```powershell
git clone https://github.com/kmntech1511/CN-WebtsiteHoTroTimKiemViecLam.git
cd CN-WebtsiteHoTroTimKiemViecLam
```

### 2. Tạo cơ sở dữ liệu

Chạy [database/WebTimViecDB.sql](database/WebTimViecDB.sql) trên SQL Server. Script tạo cơ sở dữ liệu `WebTimViecDB`, các bảng, vai trò và dữ liệu danh mục mẫu. Dùng script cho cơ sở dữ liệu mới vì các lệnh tạo bảng sẽ báo lỗi khi bảng đã tồn tại.

### 3. Cấu hình và khởi động

Từ thư mục gốc, chạy các lệnh sau trong PowerShell. Ví dụ dùng xác thực Windows và SQL Server mặc định trên máy. Nếu SSMS kết nối tới một instance khác, thay giá trị `Server=localhost` bằng tên server hoặc instance đang dùng trong SSMS.

```powershell
cd WebTimViec
$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Database=WebTimViecDB;Trusted_Connection=True;TrustServerCertificate=True'
dotnet run --launch-profile http
```

Mở [http://localhost:5262](http://localhost:5262). Biến môi trường trên ghi đè `ConnectionStrings:DefaultConnection` cho phiên PowerShell hiện tại. Khi mở terminal mới, đặt lại biến trước khi chạy. Để kiểm tra biên dịch riêng, dùng `dotnet build` trong thư mục `WebTimViec`.

## Chạy thử các chức năng

### Hồ sơ công khai

1. Đăng ký, đăng nhập và tạo một hồ sơ.
2. Chọn ngành nghề mong muốn, sau đó bấm **Công khai đầy đủ** trong mục **Hồ sơ của tôi**.
3. Mở trang chủ trong cửa sổ riêng tư, chọn nhóm ngành tương ứng và bấm **Xem hồ sơ**.

### Trang quản trị

Đăng ký một tài khoản dùng cho quản trị trên website. Sau đó chạy đoạn SQL dưới đây trên **cơ sở dữ liệu cục bộ** và thay `ten_dang_nhap_admin` bằng tên đăng nhập đã tạo.

```sql
USE WebTimViecDB;

UPDATE nguoiDung
SET MaVaiTro = vaiTro.MaVaiTro
FROM dbo.NguoiDung AS nguoiDung
CROSS JOIN dbo.VaiTro AS vaiTro
WHERE nguoiDung.TenDangNhap = N'ten_dang_nhap_admin'
  AND vaiTro.TenVaiTro = N'QuanTri';
```

Đăng xuất rồi đăng nhập lại bằng tài khoản này để vào trang quản trị. Khi đã đăng nhập, bạn cũng có thể mở [trang tổng quan quản trị](http://localhost:5262/Admin/Dashboard/Index).

## Mã nguồn

Giao diện dùng Razor, HTML, CSS và JavaScript thuần với font Be Vietnam Pro. Ứng dụng dùng Entity Framework Core để truy cập SQL Server.

```text
database/                Script khởi tạo SQL Server
WebTimViec/
├── Areas/Admin/         Razor view cho khu vực quản trị
├── Controllers/         Luồng xử lý của website và khu vực quản trị
├── Data/                AppDbContext và cấu hình ánh xạ EF Core
├── Models/              Thực thể dữ liệu và view model
├── Services/            Xử lý mật khẩu và xác thực ảnh tải lên
├── Views/               Razor view và layout dùng chung
└── wwwroot/             CSS, JavaScript, hình ảnh giao diện và ảnh tải lên
```

Ảnh đại diện và ảnh danh mục do người dùng tải lên được lưu trong `WebTimViec/wwwroot/uploads/`. Các ảnh tải lên được Git bỏ qua, ngoại trừ 10 ảnh ngành nghề và 8 ảnh nhóm ngành mẫu dưới đây. Khi chuyển dữ liệu sang máy khác cần sao chép các ảnh tải lên khác cùng với cơ sở dữ liệu.

### Ảnh nhóm ngành mẫu

Tám ảnh chụp thực tế nằm trong `WebTimViec/wwwroot/uploads/subject group/`, được gắn vào `NhomNganh.HinhAnhSmall`. Trang chủ dùng ảnh thu nhỏ, giữ bốn cột trên máy tính và dùng icon khi chưa có ảnh hoặc ảnh không tải được. Ảnh tải lên từ form quản lý nhóm ngành cũng lưu trong thư mục này. Đường dẫn URL dùng `subject%20group` vì tên thư mục có khoảng trắng.

Nguồn ảnh theo [giấy phép Pexels](https://www.pexels.com/license/):

| Tệp ảnh | Nguồn ảnh |
|---|---|
| `co-khi-dien-dien-tu.jpg` | [Thợ điện làm việc với tủ điện](https://www.pexels.com/photo/electricians-at-work-10871585/) |
| `cong-nghe-thong-tin.jpg` | [Lập trình viên làm việc với máy tính](https://www.pexels.com/photo/people-using-computers-at-work-7988079/) |
| `du-lich-nha-hang-khach-san.jpg` | [Nhân viên lễ tân khách sạn](https://www.pexels.com/photo/hospitable-woman-standing-behind-front-desk-3771087/) |
| `giao-duc-dao-tao.jpg` | [Giảng dạy trong lớp học Việt Nam](https://www.pexels.com/photo/teacher-with-learners-in-classroom-18395403/) |
| `ke-toan-tai-chinh.jpg` | [Kiểm tra chứng từ và tính toán](https://www.pexels.com/photo/a-person-examining-documents-8296970/) |
| `kinh-doanh-ban-hang.jpg` | [Gặp gỡ và bắt tay đối tác](https://www.pexels.com/photo/three-people-working-in-the-office-7654594/) |
| `logistics-van-tai.jpg` | [Nhân viên vận chuyển hàng trong kho](https://www.pexels.com/photo/men-carrying-parcels-in-a-warehouse-4487360/) |
| `marketing-truyen-thong.jpg` | [Theo dõi số liệu website](https://www.pexels.com/photo/close-up-shot-of-a-laptop-computer-12969403/) |

### Ảnh ngành nghề mẫu

Ảnh nằm trong `WebTimViec/wwwroot/uploads/industries/`, đặt tên tiếng Việt không dấu theo ngành nghề. Script khởi tạo cơ sở dữ liệu đã gắn đường dẫn ảnh cho 10 ngành nghề mẫu. Hai ảnh `kiem-thu-phan-mem.webp` và `ky-su-dien.jpg` được giữ từ ảnh sẵn có của dự án. Tám ảnh chụp còn lại lấy từ Pexels theo [giấy phép Pexels](https://www.pexels.com/license/):

| Tệp ảnh | Nguồn ảnh |
|---|---|
| `lap-trinh-vien-web.jpg` | [Bibek ghosh — màn hình HTML](https://www.pexels.com/photo/programming-data-on-a-computer-14553707/) |
| `lap-trinh-vien-mobile.jpg` | [Christina Morillo — lập trình với laptop và điện thoại](https://www.pexels.com/photo/person-holding-smartphone-while-using-laptop-1181244/) |
| `quan-tri-co-so-du-lieu.jpg` | [panumas nikhomkhai — vận hành máy chủ](https://www.pexels.com/photo/it-technician-working-in-data-center-server-room-37605911/) |
| `nhan-vien-kinh-doanh.jpg` | [Pavel Danilyuk — gặp gỡ đối tác](https://www.pexels.com/photo/three-people-working-in-the-office-7654594/) |
| `cham-soc-khach-hang.jpg` | [MART PRODUCTION — nhân viên hỗ trợ với tai nghe](https://www.pexels.com/photo/a-woman-talking-on-a-headset-while-working-7709091/) |
| `ke-toan-tong-hop.jpg` | [Mikhail Nilov — kiểm tra chứng từ và máy tính](https://www.pexels.com/photo/a-person-examining-documents-8296970/) |
| `digital-marketing.jpg` | [Atlantic Ambience — theo dõi số liệu website](https://www.pexels.com/photo/close-up-shot-of-a-laptop-computer-12969403/) |
| `giao-vien.jpg` | [C.T. PHAT — giảng dạy tại lớp học Việt Nam](https://www.pexels.com/photo/teacher-with-learners-in-classroom-18395403/) |
