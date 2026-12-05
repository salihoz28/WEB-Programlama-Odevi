using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Tur { get; set; } = string.Empty; // Kedi, Köpek, Kuş vb.

    [StringLength(50)]
    public string? Irk { get; set; }

    public DateTime DogumTarihi { get; set; }
    public double Kilo { get; set; }
    public string? FotografYolu { get; set; }

    [Required]
    public string SahipId { get; set; } = string.Empty;
    public AppUser? Sahip { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}

public class AsiKaydi
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string AsiAdi { get; set; } = string.Empty;

    public DateTime YapildigiTarih { get; set; }
    public DateTime? BirSonrakiDozTarihi { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
}