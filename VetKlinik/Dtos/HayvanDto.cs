using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Web.Dtos;

public class HayvanDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "";
    public string? Irk { get; set; }
    public DateOnly DogumTarihi { get; set; }
    public int AsiSayisi { get; set; }
}

public class AsiDto
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = "";
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
    public bool DozuGecti { get; set; }
}

public class AsiGecmisiDto
{
    public int HayvanId { get; set; }
    public string HayvanAdi { get; set; } = "";
    public string Tur { get; set; } = "";
    public List<AsiDto> Asilar { get; set; } = new();
}

public class AsiEkleDto
{
    [Required(ErrorMessage = "Aşı adı zorunludur.")]
    [StringLength(80, ErrorMessage = "Aşı adı en fazla 80 karakter olabilir.")]
    public string AsiAdi { get; set; } = "";

    [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
    public DateOnly? YapildigiTarih { get; set; }

    public DateOnly? SonrakiDozTarihi { get; set; }
}
