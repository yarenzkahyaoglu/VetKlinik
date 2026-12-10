using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class Veteriner
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string AdSoyad { get; set; } = "";

    [Required, StringLength(60)]
    public string Uzmanlik { get; set; } = "";

    public TimeOnly MesaiBaslangic { get; set; }
    public TimeOnly MesaiBitis { get; set; }

    public string? UserId { get; set; }
    public AppUser? User { get; set; }

    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
