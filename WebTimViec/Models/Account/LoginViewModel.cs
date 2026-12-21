using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace WebTimViec.Models.Account;

public class LoginViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Vui lòng nhập email hoặc tên đăng nhập.")]
    [Display(Name = "Email hoặc tên đăng nhập")]
    public string Identifier { get; set; } = string.Empty;

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    public string MatKhau { get; set; } = string.Empty;

    public bool GhiNhoDangNhap { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        string identifier = Identifier?.Trim() ?? string.Empty;
        if (identifier.Contains('@') && !Regex.IsMatch(identifier, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
        {
            yield return new ValidationResult(
                "Email chưa đúng định dạng. Ví dụ: tenban@gmail.com.",
                [nameof(Identifier)]);
        }
    }
}
