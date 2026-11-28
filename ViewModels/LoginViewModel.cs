using System.ComponentModel.DataAnnotations;

namespace StudentPortal.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email міндетті"), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз міндетті"), DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Мені еске сақта")]
    public bool RememberMe { get; set; }
}
