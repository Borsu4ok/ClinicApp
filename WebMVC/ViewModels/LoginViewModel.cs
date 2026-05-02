using System.ComponentModel.DataAnnotations;

namespace WebMVC.ViewModels;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = null!;

    [Display(Name = "Remember Me?")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}