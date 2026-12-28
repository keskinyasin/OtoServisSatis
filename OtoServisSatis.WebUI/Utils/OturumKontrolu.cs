using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using OtoServisSatis.Service.Abstract;
using System.Security.Claims;

namespace OtoServisSatis.WebUI.Utils
{
    /// <summary>Giriş çerezindeki kullanıcının hâlâ geçerli olduğunu her istekte veritabanından kontrol eder.</summary>
    public static class OturumKontrolu
    {
        public static async Task DogrulaAsync(CookieValidatePrincipalContext context)
        {
            var users = context.HttpContext.RequestServices.GetRequiredService<IUserService>();
            if (int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            {
                var kullanici = (await users.GetCustomList(k => k.Id == id)).FirstOrDefault();
                if (kullanici is not null && kullanici.AktifMi && kullanici.Rol?.Adi == context.Principal!.FindFirstValue("Role"))
                {
                    return;
                }
            }

            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
