using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hayvanın adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    [Display(Name = "Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "Tür zorunludur.")]
    [StringLength(40, ErrorMessage = "Tür en fazla 40 karakter olabilir.")]
    [Display(Name = "Türü")]
    public string Tur { get; set; } = "";

    [StringLength(60, ErrorMessage = "Irk en fazla 60 karakter olabilir.")]
    [Display(Name = "Irkı")]
    public string? Irk { get; set; }

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [Display(Name = "Doğum Tarihi")]
    public DateOnly DogumTarihi { get; set; }

    [Required(ErrorMessage = "Kilo zorunludur.")]
    [Range(0.1, 200, ErrorMessage = "Kilo 0,1 ile 200 kg arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal Kilo { get; set; }

    [StringLength(32)]
    public string? KunyeKodu { get; set; }

    [StringLength(100)]
    public string? KunyeIletisim { get; set; }

    [StringLength(300)]
    public string? KunyeNotu { get; set; }

    public string SahipId { get; set; } = "";
    public AppUser? Sahip { get; set; }

    public List<AsiKaydi> AsiKayitlari { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
