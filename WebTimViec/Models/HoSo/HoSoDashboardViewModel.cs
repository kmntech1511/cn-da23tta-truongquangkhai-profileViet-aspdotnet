namespace WebTimViec.Models.HoSo;

public class HoSoDashboardViewModel
{
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Sdt { get; set; }
    public string? AvatarUrl { get; set; }
    public int SoHoSo { get; set; }
    public int SoKyNang { get; set; }
    public int SoKinhNghiem { get; set; }
    public int SoBangCap { get; set; }
    public int SoChungChi { get; set; }
    public List<HoSoSummaryViewModel> HoSos { get; set; } = [];
    public HoSoSummaryViewModel? HoSoHoanThienNhat => HoSos
        .OrderByDescending(x => x.PhanTramHoanThien)
        .ThenByDescending(x => x.NgayCapNhat)
        .FirstOrDefault();
    public int SoHoSoCongKhai => HoSos.Count(x => x.TrangThai && x.CongKhai);
}

public class HoSoSummaryViewModel
{
    public int MaHoSo { get; set; }
    public string TieuDe { get; set; } = string.Empty;
    public string? DiaDiemMongMuon { get; set; }
    public string? HinhThucLamViec { get; set; }
    public bool TrangThai { get; set; }
    public bool CongKhai { get; set; }
    public bool CongKhaiChiTiet { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }
    public int SoKyNang { get; set; }
    public int SoKinhNghiem { get; set; }
    public int SoBangCap { get; set; }
    public int SoChungChi { get; set; }
    public int SoNganhNghe { get; set; }
    public List<HoSoCompletionItem> TieuChiHoanThien { get; set; } = [];
    public int PhanTramHoanThien => TieuChiHoanThien.Where(x => x.DaHoanThanh).Sum(x => x.SoDiem);
}

public record HoSoCompletionItem(string Ten, int SoDiem, bool DaHoanThanh, string Action);
