using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Ad { get; set; } = "";

    [Required, StringLength(40)]
    public string Tur { get; set; } = "";

    [StringLength(60)]
    public string? Irk { get; set; }

    public DateOnly DogumTarihi { get; set; }

    [Range(0.1, 200)]
    public decimal Kilo { get; set; }

    public string SahipId { get; set; } = "";
    public AppUser? Sahip { get; set; }

    public List<AsiKaydi> AsiKayitlari { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}
