namespace WebTimViec.Models.HoSo;

public class PublicResumeViewModel
{
    public int Id { get; init; }
    public string HoTen { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public string TieuDe { get; init; } = string.Empty;
    public string? DiaDiem { get; init; }
    public string? HinhThuc { get; init; }
    public string? GioiThieu { get; init; }
    public List<string> KyNangs { get; init; } = [];
    public string? TruongDaoTao { get; init; }
    public List<string> ChungChiTomTat { get; init; } = [];
}
