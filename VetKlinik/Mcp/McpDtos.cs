namespace VetKlinik.Web.Mcp;

public class HizmetDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}

public class RandevuDto
{
    public int Id { get; set; }
    public string Tarih { get; set; } = "";
    public string Hayvan { get; set; } = "";
    public string Veteriner { get; set; } = "";
    public string Hizmet { get; set; } = "";
    public string Durum { get; set; } = "";
}
