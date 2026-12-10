using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Core.Entities;

public class AppUser : IdentityUser
{
    public string AdSoyad { get; set; } = "";

    public List<EvcilHayvan> EvcilHayvanlar { get; set; } = new();
}
