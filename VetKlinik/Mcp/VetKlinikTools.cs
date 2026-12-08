using System.ComponentModel;
using ModelContextProtocol.Server;
using VetKlinik.Core.Dtos;
using VetKlinik.Core.Interfaces;

namespace VetKlinik.Web.Mcp;

[McpServerToolType]
public class VetKlinikTools(IVeterinerService vet, IEvcilHayvanService hayvan, IRandevuService randevu)
{
    [McpServerTool(Name = "uygun_saatler"), Description("Verilen gün ve hizmet için boş olan hekim ve saatleri listeler.")]
    public async Task<object> UygunSaatler(
        [Description("Hizmet Id")] int hizmetId,
        [Description("Tarih (yyyy-MM-dd)")] DateOnly tarih)
        => await vet.UygunSaatlerAsync(hizmetId, tarih);

    [McpServerTool(Name = "asi_takvimi"), Description("Kullanıcının evcil hayvanının geçmiş ve yaklaşan aşılarını döner.")]
    public async Task<object> AsiTakvimi([Description("Evcil hayvanın adı, ör. Pamuk")] string hayvanAdi)
    {
        var s = await hayvan.AsiTakvimiAsync(hayvanAdi);
        return s.Basarili ? s.Veri! : new { hata = s.Hata };
    }

    [McpServerTool(Name = "randevu_olustur"), Description("'Bekliyor' durumunda randevu oluşturur. Çakışma varsa nedenini açıklar.")]
    public async Task<object> RandevuOlustur(int evcilHayvanId, int veterinerId, int hizmetId,
        [Description("Başlangıç (yyyy-MM-ddTHH:mm)")] DateTime baslangic)
    {
        var s = await randevu.OlusturAsync(new RandevuOlusturDto(evcilHayvanId, veterinerId, hizmetId, baslangic));
        return s.Basarili ? s.Veri! : new { hata = s.Hata };
    }
}
