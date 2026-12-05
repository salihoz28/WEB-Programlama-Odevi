using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public class Veteriner
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string UzmanlikAlani { get; set; } = string.Empty; // Küçük hayvan, cerrahi vb.

    // Identity kullanıcısı ile eşleştirme (Veteriner rolü giriş yaptığında kendi randevularını görmesi için)
    public string? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<VeterinerMusaitlik> Musaitlikler { get; set; } = new List<VeterinerMusaitlik>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}

public class VeterinerMusaitlik
{
    public int Id { get; set; }
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public DayOfWeek Gun { get; set; } // Pazartesi, Salı vb.
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
}