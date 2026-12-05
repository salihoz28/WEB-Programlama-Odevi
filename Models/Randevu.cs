using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public enum RandevuDurumu
{
    Bekliyor,
    Onaylandi,
    Reddedildi,
    Tamamlandi
}

public class Randevu
{
    public int Id { get; set; }

    public DateTime BaslangicZamani { get; set; }
    public DateTime BitisZamani { get; set; } // BaslangicZamani + Hizmet.SureDakika

    public decimal Ucret { get; set; } // Randevu anındaki hizmet ücreti
    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    [StringLength(1000)]
    public string? MuayeneNotu { get; set; } // Tamamlanan randevuda hekim girer

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }
}