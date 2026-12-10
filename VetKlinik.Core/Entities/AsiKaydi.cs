using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class AsiKaydi
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string AsiAdi { get; set; } = "";

    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
}
