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

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }
}
