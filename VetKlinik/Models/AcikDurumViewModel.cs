namespace VetKlinik.Web.Models;

public class AcikVeteriner
{
    public string AdSoyad { get; set; } = "";
    public string Uzmanlik { get; set; } = "";
    public TimeOnly MesaiBitis { get; set; }
    public TimeOnly? IlkBosSaat { get; set; }
    public string HizmetAdi { get; set; } = "";
}

public class AcikDurumViewModel
{
    public List<AcikVeteriner> Veterinerler { get; set; } = new();
    public TimeOnly? SonrakiAcilis { get; set; }
    public bool SonrakiAcilisYarin { get; set; }

    public bool AcikMi => Veterinerler.Count > 0;
}
