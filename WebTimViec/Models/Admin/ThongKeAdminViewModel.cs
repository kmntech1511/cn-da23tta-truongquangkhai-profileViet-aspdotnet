namespace WebTimViec.Models.Admin;

public class ThongKeAdminViewModel
{
    public int? Nam { get; set; }
    public int? Thang { get; set; }
    public List<int> CacNam { get; set; } = [];
    public DateTime ThoiDiemThongKe { get; set; }
    public const int SoNguoiMoiTrang = 10;
    public int Trang { get; set; } = 1;
    public int TongKetQua { get; set; }
    public int DangHoatDongTrongKy { get; set; }
    public int SoTrang => Math.Max(1, (int)Math.Ceiling(TongKetQua / (double)SoNguoiMoiTrang));
    public string PhamVi => (Thang.HasValue ? $"Tháng {Thang} · " : "Tất cả các tháng · ")
        + (Nam.HasValue ? $"Năm {Nam}" : "Tất cả các năm");
    public int TongNguoiTimViec { get; set; }
    public int NguoiDangHoatDong { get; set; }
    public int NguoiDaKhoa => TongNguoiTimViec - NguoiDangHoatDong;
    public int TongHoSo { get; set; }
    public int HoSoCongKhai { get; set; }
    public int TongNhomNganh { get; set; }
    public int TongNganhNghe { get; set; }
    public int TongKyNang { get; set; }
    public int TongBangCap { get; set; }
    public int TongChungChi { get; set; }
    public List<NguoiTimViecItemViewModel> NguoiDung { get; set; } = [];
    public List<ThongKeNhomNganhItemViewModel> HoSoTheoNhomNganh { get; set; } = [];
    public List<ThongKeNguoiTimViecTheoThangViewModel> NguoiTimViecTheoThang { get; set; } = [];
}

public class ThongKeNhomNganhItemViewModel
{
    public string TenNhomNganh { get; set; } = string.Empty;
    public int SoLuongHoSo { get; set; }
}

public class ThongKeNguoiTimViecTheoThangViewModel
{
    public int Thang { get; set; }
    public int SoLuong { get; set; }
}
