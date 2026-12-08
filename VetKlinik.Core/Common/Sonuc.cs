namespace VetKlinik.Core.Common;

public enum HataTuru { Yok, Dogrulama, BulunamadiVeyaYetkisiz, Cakisma }

public record Sonuc<T>(bool Basarili, T? Veri, string? Hata, HataTuru Tur)
{
    public static Sonuc<T> Ok(T veri) => new(true, veri, null, HataTuru.Yok);
    public static Sonuc<T> Fail(string hata, HataTuru tur) => new(false, default, hata, tur);
}
