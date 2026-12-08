using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Core.Entities;

public class UzmanlikAlani
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Ad { get; set; } = "";
    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}
