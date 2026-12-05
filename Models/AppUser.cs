using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinikSistemi.Models;

public class AppUser : IdentityUser
{
    public string AdSoyad { get; set; } = string.Empty;

    // Bir hayvan sahibinin birden fazla evcil hayvanı olabilir
    public ICollection<EvcilHayvan> EvcilHayvanlar { get; set; } = new List<EvcilHayvan>();

    // Eğer kullanıcı Veteriner rolündeyse ilişkili veteriner profili
    public Veteriner? VeterinerProfili { get; set; }
}