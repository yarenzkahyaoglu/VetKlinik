namespace VetKlinik.Core.Dtos;

public record VeterinerDto(int Id, string AdSoyad, string KlinikAdi, IReadOnlyList<string> UzmanlikAlanlari);
