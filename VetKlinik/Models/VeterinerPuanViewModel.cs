namespace VetKlinik.Web.Models;

public class VeterinerPuanViewModel
{
    public string AdSoyad { get; set; } = "";
    public string Uzmanlik { get; set; } = "";
    public TimeOnly MesaiBaslangic { get; set; }
    public TimeOnly MesaiBitis { get; set; }
    public List<string> Hizmetler { get; set; } = new();
    public double? Ortalama { get; set; }
    public int PuanSayisi { get; set; }
}
