using System.Security.Cryptography;
using System.Text;

namespace VetKlinik.Web.Mcp;

public static class McpAnahtar
{
    public const string Saglayici = "VetKlinikMcp";
    public const string Ad = "AnahtarHash";
    public const string SonKullanim = "SonKullanim";

    public static string Uret() =>
        "vk_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLower();

    public static string Hashle(string anahtar) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(anahtar)));
}
