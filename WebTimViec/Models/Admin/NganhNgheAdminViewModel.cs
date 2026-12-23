using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Admin;

public class NganhNgheAdminViewModel
{
    public int MaNganh { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm ngành.")]
    [Display(Name = "Nhóm ngành")]
    public int MaNhomNganh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên ngành nghề.")]
    [StringLength(150, ErrorMessage = "Tên ngành nghề không được vượt quá 150 ký tự.")]
    [Display(Name = "Tên ngành nghề")]
    public string TenNganh { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Ảnh đại diện ngành nghề")]
    public IFormFile? AnhTaiLen { get; set; }

    [StringLength(255)]
    [Display(Name = "Đường dẫn ảnh")]
    public string? HinhAnhSmall { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool TrangThai { get; set; } = true;
}
