using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class Hizmet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hizmet adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "Süre zorunludur.")]
    [Range(5, 240, ErrorMessage = "Süre 5 ile 240 dakika arasında olmalıdır.")]
    [Display(Name = "Süre (dakika)")]
    public int SureDakika { get; set; }

    [Required(ErrorMessage = "Ücret zorunludur.")]
    [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100000 arasında olmalıdır.")]
    [Display(Name = "Ücret (₺)")]
    public decimal Ucret { get; set; }

    public List<Veteriner> Veterinerler { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
