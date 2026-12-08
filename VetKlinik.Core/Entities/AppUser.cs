using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Core.Entities;

public class AppUser : IdentityUser
{
    public string AdSoyad { get; set; } = "";
    public string? McpTokenHash { get; set; }

    public ICollection<EvcilHayvan> EvcilHayvanlar { get; set; } = new List<EvcilHayvan>();
}
