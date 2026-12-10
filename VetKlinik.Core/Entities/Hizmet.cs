using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class Hizmet
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Ad { get; set; } = "";

    [Range(5, 240)]
    public int SureDakika { get; set; }

    [Range(0, 100000)]
    public decimal Ucret { get; set; }

    public List<Veteriner> Veterinerler { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
