namespace VetKlinik.Core.Entities;

using VetKlinik.Core.Enums;

public class Randevu
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }
    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    public DateTime Baslangic { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public DateTime Bitis => Baslangic.AddMinutes(SureDakika);

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public MuayeneNotu? MuayeneNotu { get; set; }
}
