using System;
using System.ComponentModel.DataAnnotations;

namespace WebMVC.ViewModels;

public class RegisterViewModel
{
    [Required]
    [Display(Name = "Email")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = null!;

    [Required]
    [Display(Name = "Password")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    [Display(Name = "Confirm Password")]
    [DataType(DataType.Password)]
    public string PasswordConfirm { get; set; } = null!;

    [Required]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = null!;

    [Required]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = null!;

    [Required]
    [Display(Name = "Address")]
    public string Address { get; set; } = null!;

    [Required]
    [Display(Name = "Gender")]
    public string Gender { get; set; } = null!;

    [Required]
    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateOnly Dateofbirth { get; set; }
}