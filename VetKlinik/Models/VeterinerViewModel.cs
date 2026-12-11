using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Models;

public class VeterinerViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string? Sifre { get; set; }

    [Required(ErrorMessage = "Uzmanlık zorunludur.")]
    [StringLength(60, ErrorMessage = "Uzmanlık en fazla 60 karakter olabilir.")]
    [Display(Name = "Uzmanlık")]
    public string Uzmanlik { get; set; } = "";

    [Required(ErrorMessage = "Mesai başlangıcı zorunludur.")]
    [Display(Name = "Mesai Başlangıcı")]
    public TimeOnly MesaiBaslangic { get; set; } = new TimeOnly(9, 0);

    [Required(ErrorMessage = "Mesai bitişi zorunludur.")]
    [Display(Name = "Mesai Bitişi")]
    public TimeOnly MesaiBitis { get; set; } = new TimeOnly(17, 0);

    [Display(Name = "Verdiği Hizmetler")]
    public List<int> SeciliHizmetler { get; set; } = new();
}
