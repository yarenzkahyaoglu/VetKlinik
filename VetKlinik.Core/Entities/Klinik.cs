using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class Klinik
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Ad { get; set; } = "";
    [StringLength(250)] public string? Adres { get; set; }
    [Phone] public string? Telefon { get; set; }

    public ICollection<CalismaSaati> CalismaSaatleri { get; set; } = new List<CalismaSaati>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}
