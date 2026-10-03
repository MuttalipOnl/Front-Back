using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class AccountCreateModel
{
    [Required]
    [Display(Name = "Ad Soyad")]
    // [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage ="Sadece sayı ve harf giriniz.")]
    public string? AdSoyad { get; set; } 

    [Required]
    [Display(Name = "Email")]
    [EmailAddress]
    public string? Email { get; set; } 

    [Required]
    [Display(Name = "Parola")]
    [DataType(DataType.Password)]
    public string? Password { get; set; } 

    [Required]
    [Display(Name = "Parola")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage ="Parolalar Eşleşmiyor")]
    public string? ConfirmPassword { get; set; } 
}