using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebTimViec.Models.HoSo;

public class CreateHoSoViewModel : IValidatableObject
{
    // Source: Resolution 202/2025/QH15; 28 provinces and 6 municipalities.
    public static IReadOnlyList<string> TinhThanh { get; } = Array.AsReadOnly(new[]
    {
        "Thành phố Hà Nội", "Thành phố Hải Phòng", "Thành phố Huế", "Thành phố Đà Nẵng",
        "Thành phố Hồ Chí Minh", "Thành phố Cần Thơ",
        "An Giang", "Bắc Ninh", "Cà Mau", "Cao Bằng", "Đắk Lắk", "Điện Biên", "Đồng Nai",
        "Đồng Tháp", "Gia Lai", "Hà Tĩnh", "Hưng Yên", "Khánh Hòa", "Lai Châu", "Lâm Đồng",
        "Lạng Sơn", "Lào Cai", "Nghệ An", "Ninh Bình", "Phú Thọ", "Quảng Ngãi", "Quảng Ninh",
        "Quảng Trị", "Sơn La", "Tây Ninh", "Thái Nguyên", "Thanh Hóa", "Tuyên Quang", "Vĩnh Long"
    });

    public static string? ChuanHoaDiaDiem(string? value)
    {
        var trimmed = value?.Trim();
        return TinhThanh.FirstOrDefault(x => string.Equals(x, trimmed, StringComparison.OrdinalIgnoreCase)) ?? trimmed;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(DiaDiemMongMuon)
            && !TinhThanh.Contains(DiaDiemMongMuon.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            yield return new ValidationResult("Vui lòng chọn địa điểm trong danh sách 34 tỉnh, thành hiện hành.", [nameof(DiaDiemMongMuon)]);
        }
    }

    public int MaHoSo { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề hồ sơ.")]
    [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự.")]
    [Display(Name = "Tiêu đề hồ sơ")]
    public string TieuDe { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Giới thiệu bản thân")]
    public string? GioiThieuBanThan { get; set; }

    [StringLength(500)]
    [Display(Name = "Mục tiêu nghề nghiệp")]
    public string? MucTieuNgheNghiep { get; set; }

    [StringLength(50)]
    [Display(Name = "Hình thức làm việc")]
    public string? HinhThucLamViec { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999", ErrorMessage = "Mức lương phải từ 0 đến 999.999.999.999.999.999 VND.")]
    [ModelBinder(BinderType = typeof(VietnameseSalaryBinder))]
    [Display(Name = "Mức lương mong muốn")]
    public decimal? MucLuongMongMuon { get; set; }

    [StringLength(200)]
    [Display(Name = "Địa điểm mong muốn")]
    public string? DiaDiemMongMuon { get; set; }
}

// Keep presentation separators out of the stored decimal value, independently of server culture.
public sealed class VietnameseSalaryBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        if (value != ValueProviderResult.None) context.ModelState.SetModelValue(context.ModelName, value);
        var input = value.FirstValue?.Trim();
        if (string.IsNullOrEmpty(input))
        {
            context.Result = ModelBindingResult.Success(null);
        }
        else if (input.Length <= 35 && Regex.IsMatch(input, @"\A(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)\z")
            && decimal.TryParse(input.Replace(".", ""), NumberStyles.None, CultureInfo.InvariantCulture, out var amount)
            && amount <= 999999999999999999m)
        {
            context.Result = ModelBindingResult.Success(amount);
        }
        else
        {
            context.ModelState.TryAddModelError(context.ModelName, "Nhập số tiền nguyên, không âm, tối đa 18 chữ số. Ví dụ: 10.000.000.");
        }

        return Task.CompletedTask;
    }
}
