using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace WebTimViec.Models.HoSo;

public class ChungChiViewModel
{
    public int MaHoSo { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn chứng chỉ.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn chứng chỉ trong danh sách.")]
    public int MaChungChi { get; set; }

    [StringLength(100, ErrorMessage = "Số hiệu không được vượt quá 100 ký tự.")]
    [Display(Name = "Số hiệu")]
    public string? SoHieu { get; set; }

    [Display(Name = "Ngày cấp")]
    [ModelBinder(BinderType = typeof(DayMonthYearDateBinder))]
    public DateOnly? NgayCap { get; set; }

    [Display(Name = "Ngày hết hạn")]
    [ModelBinder(BinderType = typeof(DayMonthYearDateBinder))]
    public DateOnly? NgayHetHan { get; set; }

    [StringLength(200, ErrorMessage = "Nơi cấp không được vượt quá 200 ký tự.")]
    [Display(Name = "Nơi cấp")]
    public string? NoiCap { get; set; }
}

public class ChungChiItemViewModel
{
    public int MaChungChi { get; set; }
    public string TenChungChi { get; set; } = string.Empty;
    public string? LoaiChungChi { get; set; }
    public string? SoHieu { get; set; }
    public DateOnly? NgayCap { get; set; }
    public DateOnly? NgayHetHan { get; set; }
    public string? NoiCap { get; set; }
}
