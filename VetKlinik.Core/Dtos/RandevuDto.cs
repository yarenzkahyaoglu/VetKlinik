namespace VetKlinik.Core.Dtos;

public record RandevuDto(int Id, string HayvanAdi, string VeterinerAdi, string HizmetAdi,
    DateTime Baslangic, int SureDakika, decimal Ucret, string Durum);

public record RandevuOlusturDto(int EvcilHayvanId, int VeterinerId, int HizmetId, DateTime Baslangic);
