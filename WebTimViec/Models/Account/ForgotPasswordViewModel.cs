using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Account;

public class ForgotPasswordViewModel
{
    [Display(Name = "Email đã đăng ký")]
    [Required(ErrorMessage = "Vui lòng nhập email đã đăng ký.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string Email { get; set; } = string.Empty;
}
