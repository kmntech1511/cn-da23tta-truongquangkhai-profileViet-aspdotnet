using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Admin;

public class NhomNganhAdminViewModel
{
    public int MaNhomNganh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên nhóm ngành.")]
    [StringLength(150, ErrorMessage = "Tên nhóm ngành không được vượt quá 150 ký tự.")]
    [Display(Name = "Tên nhóm ngành")]
    public string TenNhomNganh { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Ảnh đại diện nhóm ngành")]
    public IFormFile? AnhTaiLen { get; set; }

    [StringLength(255)]
    [Display(Name = "Đường dẫn ảnh")]
    public string? HinhAnhSmall { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool TrangThai { get; set; } = true;
}
