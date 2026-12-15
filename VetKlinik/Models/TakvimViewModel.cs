using VetKlinik.Core.Entities;

namespace VetKlinik.Web.Models;

public class TakvimViewModel
{
    public DateOnly HaftaBasi { get; set; }
    public List<Randevu> Randevular { get; set; } = new();
    public int BaslangicSaati { get; set; } = 9;
    public int BitisSaati { get; set; } = 17;
    public bool VeterinerGoster { get; set; }
    public string? DetayAction { get; set; }
    public Dictionary<string, string> RotaDegerleri { get; set; } = new();

    public void SaatleriAyarla(int baslangic, int bitis)
    {
        BaslangicSaati = baslangic;
        BitisSaati = bitis;
        foreach (var r in Randevular)
        {
            var son = r.Tarih.AddMinutes(r.Hizmet!.SureDakika);
            BaslangicSaati = Math.Min(BaslangicSaati, r.Tarih.Hour);
            BitisSaati = Math.Max(BitisSaati, son.Minute > 0 ? son.Hour + 1 : son.Hour);
        }
        BitisSaati = Math.Min(Math.Max(BitisSaati, BaslangicSaati + 1), 24);
    }

    public static DateOnly PazartesiBul(DateOnly tarih) =>
        tarih.AddDays(-(((int)tarih.DayOfWeek + 6) % 7));
}
