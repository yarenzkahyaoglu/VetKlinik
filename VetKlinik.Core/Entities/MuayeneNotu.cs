using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class MuayeneNotu
{
    public int Id { get; set; }
    public int RandevuId { get; set; }
    public Randevu? Randevu { get; set; }
    [Required, StringLength(2000)] public string Not { get; set; } = "";
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
}
