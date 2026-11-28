using System.ComponentModel.DataAnnotations;

namespace StudentPortal.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Email міндетті"), EmailAddress(ErrorMessage = "Email форматы қате")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Аты міндетті"), StringLength(50)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегі міндетті"), StringLength(50)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз міндетті"), DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді қайталаңыз"), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Құпиясөздер сәйкес емес")]
    [Display(Name = "Құпиясөзді растау")]
    public string ConfirmPassword { get; set; } = string.Empty;
    // Рөл өрісі ЖОҚ: рөлді клиенттен қабылдамаймыз, сервер өзі "Student" береді
}
