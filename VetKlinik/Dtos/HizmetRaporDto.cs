namespace VetKlinik.Web.Dtos;

public class HizmetRaporDto
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = "";
    public decimal Ucret { get; set; }
    public int ToplamRandevu { get; set; }
    public int OnaylananVeTamamlanan { get; set; }
    public int IptalVeRed { get; set; }
    public decimal Ciro { get; set; }
}
