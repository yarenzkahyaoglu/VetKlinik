using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models;

public class MuayeneTamamlaViewModel
{
    public int RandevuId { get; set; }

    [Required(ErrorMessage = "Randevuyu tamamlamak için muayene notu yazmalısınız.")]
    [StringLength(2000, ErrorMessage = "Muayene notu en fazla 2000 karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string? MuayeneNotu { get; set; }

    [Range(0.1, 200, ErrorMessage = "Kilo 0,1 ile 200 kg arasında olmalıdır.")]
    [Display(Name = "Ölçülen Kilo (kg)")]
    public decimal? Kilo { get; set; }
}
