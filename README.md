<p align="center">
  <img src="WebTimViec/wwwroot/images/branding/logo-icon-512.png" width="72" height="72" alt="Logo ProfileViet" />
</p>

<h1 align="center">ProfileViet</h1>

<p align="center">
  Website tạo, quản lý và chia sẻ hồ sơ tìm việc cho người lao động.
</p>

<p align="center">
  Đồ án chuyên ngành · ASP.NET Core MVC · .NET 10 · SQL Server
</p>

## Giới thiệu

ProfileViet là đồ án chuyên ngành với đề tài **Xây dựng website hỗ trợ tìm kiếm việc làm cho người lao động**. Website giúp người tìm việc tập hợp thông tin, quản lý nhiều CV và chia sẻ hồ sơ công khai để người xem tìm hiểu năng lực ứng viên.

Hệ thống có hai vai trò tài khoản: **Người tìm việc** và **Quản trị viên**. Khách chưa đăng nhập có thể xem những hồ sơ được cho phép công khai.

## Chức năng chính

| Đối tượng | Chức năng |
| --- | --- |
| Người tìm việc | Đăng ký, đăng nhập; cập nhật thông tin cá nhân và ảnh đại diện; tạo, sửa, xóa CV; quản lý kinh nghiệm, kỹ năng, bằng cấp, chứng chỉ và ngành nghề mong muốn. |
| Khách truy cập | Xem hồ sơ công khai, lọc theo nhóm ngành và chuyển trang kết quả. |
| Quản trị viên | Quản lý nhóm ngành, ngành nghề, kỹ năng, bằng cấp và chứng chỉ; tìm kiếm, khóa, mở khóa và xóa tài khoản người tìm việc; xem, xóa CV; thống kê người đăng ký theo tháng, năm và hồ sơ theo nhóm ngành. |

Chủ hồ sơ có thể chọn công khai cơ bản hoặc đầy đủ, chia sẻ liên kết và thu hồi công khai khi cần.

## Công nghệ

- **Ứng dụng:** C#, ASP.NET Core MVC, .NET 10 và Razor Views.
- **Dữ liệu:** Entity Framework Core 10 và SQL Server.
- **Giao diện:** HTML, CSS, JavaScript; phông chữ Be Vietnam Pro.
- **Xác thực:** cookie và phân quyền theo vai trò.

## Cài đặt và chạy

### 1. Chuẩn bị và tải mã nguồn

Cài **Git**, **.NET 10 SDK**, **SQL Server** và **SQL Server Management Studio (SSMS)**. Máy cần kết nối Internet trong lần đầu khôi phục các gói NuGet.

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

### 4. Tạo tài khoản quản trị trên máy cá nhân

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

## Cấu trúc thư mục

```text
database/               Script khởi tạo SQL Server
thesis/                 Báo cáo Word, slide và bản PDF khi có
WebTimViec/
├── Areas/Admin/         Razor view cho khu vực quản trị
├── Controllers/         Luồng xử lý của website và khu vực quản trị
├── Data/                AppDbContext và cấu hình ánh xạ EF Core
├── Models/              Thực thể dữ liệu và view model
├── Services/            Xử lý mật khẩu và xác thực ảnh tải lên
├── Views/               Razor view và layout dùng chung
└── wwwroot/             CSS, JavaScript, hình ảnh giao diện và ảnh tải lên
```

Khi chuyển dự án sang máy khác, sao chép cơ sở dữ liệu và các ảnh tải lên trong `WebTimViec/wwwroot/uploads/`. Git chỉ lưu các ảnh danh mục mẫu được cho phép trong `.gitignore`.

## Tài liệu đồ án

- [Báo cáo Word](thesis/doc/BaoCaoCN.docx).
- [Slide thuyết trình](thesis/abs/SlideBaoCao.pptx).
- Thư mục `thesis/pdf/` dành cho bản báo cáo PDF sau khi xuất từ Word.

## Thực hiện

- **Sinh viên:** Trương Quang Khải — MSSV: 110123019 — Lớp: DA23TTA.
- **Giảng viên hướng dẫn:** TS. Nguyễn Trần Diễm Hạnh.
- **Liên hệ:** buufact1511@gmail.com · 0947 045 501.
