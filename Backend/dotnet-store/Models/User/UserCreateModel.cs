using System.ComponentModel.DataAnnotations;

namespace dotnet_store.Models;

public class UserCreateModel
{
    [Required]
    [Display(Name = "Ad Soyad")]
    public string? AdSoyad { get; set; } 

    [Required]
    [Display(Name = "Email")]
    [EmailAddress]
    public string? Email { get; set; } 

    
}