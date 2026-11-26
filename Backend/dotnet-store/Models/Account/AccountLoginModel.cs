using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class AccountLoginModel
{

    [Required]
    [Display(Name = "Email")]
    [EmailAddress]
    public string? Email { get; set; } 

    [Required]
    [Display(Name = "Parola")]
    [DataType(DataType.Password)]
    public string? Password { get; set; } 

    public bool BeniHatirla { get; set; } = true;
}