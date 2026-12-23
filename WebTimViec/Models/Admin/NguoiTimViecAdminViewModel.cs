namespace WebTimViec.Models.Admin;

public class NguoiTimViecAdminViewModel
{
    public string? TuKhoa { get; set; }
    public bool? TrangThai { get; set; }
    public const int SoNguoiMoiTrang = 10;
    public int Trang { get; set; } = 1;
    public int TongKetQua { get; set; }
    public int TongNguoiDung { get; set; }
    public int DangHoatDong { get; set; }
    public int DaKhoa => TongNguoiDung - DangHoatDong;
    public int SoTrang => Math.Max(1, (int)Math.Ceiling(TongKetQua / (double)SoNguoiMoiTrang));
    public List<NguoiTimViecItemViewModel> NguoiDung { get; set; } = [];
}

public class NguoiTimViecItemViewModel
{
    public int MaNguoiDung { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Sdt { get; set; }
    public DateTime NgayDangKy { get; set; }
    public DateTime? LanDangNhapCuoi { get; set; }
    public bool TrangThai { get; set; }
    public int SoLuongHoSo { get; set; }
}
