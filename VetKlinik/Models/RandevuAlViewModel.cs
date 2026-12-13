using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models;

public class RandevuAlViewModel
{
    [Required(ErrorMessage = "Evcil hayvan seçmelisiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hizmet seçmelisiniz.")]
    [Display(Name = "Hizmet")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Veteriner seçmelisiniz.")]
    [Display(Name = "Veteriner")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "Tarih zorunludur.")]
    [Display(Name = "Tarih")]
    public DateOnly? Tarih { get; set; }

    [Required(ErrorMessage = "Saat zorunludur.")]
    [Display(Name = "Saat")]
    public TimeOnly? Saat { get; set; }
}
