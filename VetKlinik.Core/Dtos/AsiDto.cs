namespace VetKlinik.Core.Dtos;

public record AsiDto(int Id, string AsiAdi, DateOnly YapildigiTarih, DateOnly? SonrakiDozTarihi);

public record AsiTakvimiDto(int EvcilHayvanId, string HayvanAdi,
    IReadOnlyList<AsiDto> Gecmis, IReadOnlyList<AsiDto> Yaklasan);
