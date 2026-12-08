using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class EvcilHayvan
{
    public int Id { get; set; }
    public string SahipId { get; set; } = "";
    public AppUser? Sahip { get; set; }
    [Required, StringLength(50)] public string Ad { get; set; } = "";
    [Required, StringLength(40)] public string Tur { get; set; } = "";
    [StringLength(60)] public string? Irk { get; set; }
    public DateOnly DogumTarihi { get; set; }
    [Range(0.01, 500)] public decimal Kilo { get; set; }
    public string? FotografYolu { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
