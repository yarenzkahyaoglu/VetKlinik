using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class Veteriner
{
    public int Id { get; set; }
    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }
    public string UserId { get; set; } = "";
    public AppUser? User { get; set; }
    [Required, StringLength(100)] public string AdSoyad { get; set; } = "";

    public ICollection<UzmanlikAlani> UzmanlikAlanlari { get; set; } = new List<UzmanlikAlani>();
    public ICollection<VeterinerHizmet> Hizmetler { get; set; } = new List<VeterinerHizmet>();
    public ICollection<Musaitlik> Musaitlikler { get; set; } = new List<Musaitlik>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
