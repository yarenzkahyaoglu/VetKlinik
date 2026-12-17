namespace VetKlinik.Web.Dtos;

public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Uzmanlik { get; set; } = "";
    public string MesaiBaslangic { get; set; } = "";
    public string MesaiBitis { get; set; } = "";
    public List<string> Hizmetler { get; set; } = new();
}

public class UygunVeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Uzmanlik { get; set; } = "";
    public List<string> BosSaatler { get; set; } = new();
}
