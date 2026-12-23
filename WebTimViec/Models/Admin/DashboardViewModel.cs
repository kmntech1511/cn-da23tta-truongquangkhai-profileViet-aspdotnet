namespace WebTimViec.Models.Admin;

public sealed class DashboardViewModel
{
    public int TongNguoiTimViec { get; init; }
    public int TongHoSo { get; init; }
    public int HoSoCongKhai { get; init; }
    public int TongNhomNganh { get; init; }
    public int TongNganhNghe { get; init; }
    public int NguoiTimViecMoiTrongThang { get; init; }
    public int HoSoMoiTrongThang { get; init; }
    public int NhomNganhDangHien { get; init; }
    public int NganhNgheDangHien { get; init; }
    public DateTime ThoiDiemThongKe { get; init; }
    public const int SoHoSoMoiTrang = 5;
    public string? TenDangNhapTimKiem { get; init; }
    public int? MaNguoiDung { get; init; }
    public int TrangHoSo { get; init; } = 1;
    public int TongHoSoKetQua { get; init; }
    public int SoTrangHoSo => Math.Max(1, (int)Math.Ceiling(TongHoSoKetQua / (double)SoHoSoMoiTrang));
    public List<DashboardRecentResume> HoSoMoiNhat { get; init; } = [];
    public List<DashboardRecentUser> TaiKhoanMoiNhat { get; init; } = [];
}

public sealed record DashboardRecentResume(
    int MaHoSo, string TieuDe, string HoTen, string TenDangNhap, DateTime NgayTao, bool DangCongKhai);

public sealed record DashboardRecentUser(
    string HoTen, string TenDangNhap, DateTime NgayDangKy, bool TrangThai);
