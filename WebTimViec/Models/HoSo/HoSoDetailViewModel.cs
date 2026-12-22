using WebTimViec.Models.Entities;

namespace WebTimViec.Models.HoSo;

public class HoSoDetailViewModel
{
    public int MaHoSo { get; set; }
    public bool IsPublicView { get; set; }
    public bool ShowAdditionalSections { get; set; } = true;
    public string HoTen { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Sdt { get; set; }
    public string TieuDe { get; set; } = string.Empty;
    public string? GioiThieuBanThan { get; set; }
    public string? MucTieuNgheNghiep { get; set; }
    public string? HinhThucLamViec { get; set; }
    public decimal? MucLuongMongMuon { get; set; }
    public string? DiaDiemMongMuon { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? NgayCapNhat { get; set; }
    public List<ExperienceDetailViewModel> KinhNghiems { get; set; } = [];
    public List<SkillDetailViewModel> KyNangs { get; set; } = [];
    public List<CredentialDetailViewModel> BangCaps { get; set; } = [];
    public List<CredentialDetailViewModel> ChungChis { get; set; } = [];
    public List<string> NganhNghes { get; set; } = [];

    // Both CV pages use the same mapping so full public content matches the owner's CV.
    public static HoSoDetailViewModel FromResume(HoSoTimViec resume, bool isPublicView = false)
    {
        bool full = !isPublicView || resume.CongKhaiChiTiet;
        var user = resume.MaNguoiDungNavigation;
        return new HoSoDetailViewModel
        {
            MaHoSo = resume.MaHoSo,
            IsPublicView = isPublicView,
            ShowAdditionalSections = full,
            HoTen = user.HoTen,
            AvatarUrl = user.AnhDaiDienSmall,
            Email = full ? user.Email : string.Empty,
            Sdt = full ? user.Sdt : null,
            TieuDe = resume.TieuDe,
            GioiThieuBanThan = resume.GioiThieuBanThan,
            MucTieuNgheNghiep = full ? resume.MucTieuNgheNghiep : null,
            HinhThucLamViec = resume.HinhThucLamViec,
            MucLuongMongMuon = full ? resume.MucLuongMongMuon : null,
            DiaDiemMongMuon = resume.DiaDiemMongMuon,
            NgayTao = full ? resume.NgayTao : default,
            NgayCapNhat = full ? resume.NgayCapNhat : null,
            KinhNghiems = full ? resume.KinhNghiemLamViecs.OrderByDescending(x => x.TuNgay)
                .Select(x => new ExperienceDetailViewModel
                {
                    ChucDanh = x.ChucDanh, TenCongTy = x.TenCongTy, DiaDiem = x.DiaDiemLamViec,
                    TuNgay = x.TuNgay, DenNgay = x.DenNgay, MoTa = x.MoTaCongViec
                }).ToList() : [],
            KyNangs = resume.CoKyNangs.Where(x => full || x.MaKyNangNavigation.TrangThai)
                .OrderBy(x => x.MaKyNangNavigation.TenKyNang)
                .Select(x => new SkillDetailViewModel
                {
                    TenKyNang = x.MaKyNangNavigation.TenKyNang,
                    MucDo = full ? x.MucDo : null,
                    SoNamSuDung = full ? x.SoNamSuDung : null
                }).ToList(),
            BangCaps = full ? resume.CoBangCaps.OrderByDescending(x => x.NamTotNghiep).ThenBy(x => x.MaBangCap)
                .Select(x => new CredentialDetailViewModel
                {
                    Ten = x.MaBangCapNavigation.TenBangCap, PhuDe = x.MaBangCapNavigation.CapDo,
                    NoiCap = x.TruongDaoTao, ChuyenNganh = x.ChuyenNganh, NamTotNghiep = x.NamTotNghiep
                }).ToList() : [],
            ChungChis = full ? resume.DatChungChis.OrderByDescending(x => x.NgayCap).ThenBy(x => x.MaChungChi)
                .Select(x => new CredentialDetailViewModel
                {
                    Ten = x.MaChungChiNavigation.TenChungChi, PhuDe = x.MaChungChiNavigation.LoaiChungChi,
                    NoiCap = x.NoiCap, NgayCap = x.NgayCap, NgayHetHan = x.NgayHetHan
                }).ToList() : [],
            NganhNghes = full ? resume.MaNganhs.OrderBy(x => x.TenNganh).Select(x => x.TenNganh).ToList() : []
        };
    }
}

public class ExperienceDetailViewModel
{
    public string ChucDanh { get; set; } = string.Empty;
    public string TenCongTy { get; set; } = string.Empty;
    public string? DiaDiem { get; set; }
    public DateOnly TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? MoTa { get; set; }
}

public class SkillDetailViewModel
{
    public string TenKyNang { get; set; } = string.Empty;
    public string? MucDo { get; set; }
    public decimal? SoNamSuDung { get; set; }
}

public class CredentialDetailViewModel
{
    public string Ten { get; set; } = string.Empty;
    public string? PhuDe { get; set; }
    public string? NoiCap { get; set; }
    public string? ChuyenNganh { get; set; }
    public int? NamTotNghiep { get; set; }
    public DateOnly? NgayCap { get; set; }
    public DateOnly? NgayHetHan { get; set; }
}
