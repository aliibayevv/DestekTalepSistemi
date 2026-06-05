using System.ComponentModel.DataAnnotations;

namespace DestekTalepSistemi.Models;

// Basit cookie tabanli kimlik dogrulama icin kullanici tablosu.
// Rol: "Musteri" veya "Destek" (rol bazli yetkilendirme).
public class AppUser
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Role { get; set; } = "Musteri";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
