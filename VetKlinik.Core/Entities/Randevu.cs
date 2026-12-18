using System.ComponentModel.DataAnnotations;
using VetKlinik.Core.Enums;

namespace VetKlinik.Core.Entities;

public class Randevu
{
    public int Id { get; set; }

    public DateTime Tarih { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    [StringLength(2000)]
    public string? MuayeneNotu { get; set; }

    public bool AsistanlaAlindi { get; set; }

    [Range(0.1, 200, ErrorMessage = "Kilo 0,1 ile 200 kg arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal? Kilo { get; set; }

    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
    public int? Puan { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }
}
