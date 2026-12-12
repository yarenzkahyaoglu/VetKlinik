using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class AsiKaydi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Aşı adı zorunludur.")]
    [StringLength(80, ErrorMessage = "Aşı adı en fazla 80 karakter olabilir.")]
    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; } = "";

    [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
    [Display(Name = "Yapıldığı Tarih")]
    public DateOnly YapildigiTarih { get; set; }

    [Display(Name = "Sonraki Doz Tarihi")]
    public DateOnly? SonrakiDozTarihi { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }
}
