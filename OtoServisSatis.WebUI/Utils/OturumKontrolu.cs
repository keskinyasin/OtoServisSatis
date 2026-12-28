using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using OtoServisSatis.Service.Abstract;
using System.Security.Claims;

namespace OtoServisSatis.WebUI.Utils
{
    /// <summary>Giriş çerezindeki kullanıcının hâlâ geçerli olduğunu her istekte veritabanından kontrol eder.</summary>
    public static class OturumKontrolu
    {
        private static DateTimeOffset UygulamaBaslangici;

        /// <summary>Uygulamanın başladığı anı kaydeder (Program.cs içinden bir kez çağrılır).</summary>
        public static void Baslat() => UygulamaBaslangici = DateTimeOffset.UtcNow;

        /// <summary>"Beni hatırla" seçilmezse oturum, tarayıcı açık kalsa da 2 saat işlem yapılmayınca biter.</summary>
        public static AuthenticationProperties Ozellikler(bool beniHatirla) => new()
        {
            IsPersistent = beniHatirla,
            ExpiresUtc = beniHatirla ? null : DateTimeOffset.UtcNow.AddHours(2)
        };

        public static async Task DogrulaAsync(CookieValidatePrincipalContext context)
        {
            // Geliştirirken proje her çalıştırıldığında site girişsiz açılır ("Beni hatırla" seçilmediyse).
            var gelistirme = context.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment();
            if (gelistirme && !context.Properties.IsPersistent && context.Properties.IssuedUtc < UygulamaBaslangici)
            {
                await OturumuKapatAsync(context);
                return;
            }

            var users = context.HttpContext.RequestServices.GetRequiredService<IUserService>();
            if (int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            {
                var kullanici = (await users.GetCustomList(k => k.Id == id)).FirstOrDefault();
                if (kullanici is not null && kullanici.AktifMi && kullanici.Rol?.Adi == context.Principal!.FindFirstValue("Role"))
                {
                    return;
                }
            }

            await OturumuKapatAsync(context);
        }

        private static async Task OturumuKapatAsync(CookieValidatePrincipalContext context)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
