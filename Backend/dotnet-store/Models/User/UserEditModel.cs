using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class UserEditModel
{
    [Required]
    [Display(Name = "Ad Soyad")]
    public string? AdSoyad { get; set; } 

    [Required]
    [Display(Name = "Email")]
    [EmailAddress]
    public string? Email { get; set; } 

    
    [Display(Name = "Parola")]
    [DataType(DataType.Password)]
    public string? Password { get; set; } 

    
    [Display(Name = "Parola Tekrar")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage ="Parolalar Eşleşmiyor")]
    public string? ConfirmPassword { get; set; } 

    public IList<string>? SelectedRoles { get; set; }
}