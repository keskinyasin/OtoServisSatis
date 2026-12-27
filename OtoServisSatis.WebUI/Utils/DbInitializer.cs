using Microsoft.AspNetCore.Identity;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Utils
{
    /// <summary>Uygulama açılırken gerekli rolleri ve ilk yöneticiyi hazırlar.</summary>
    public static class DbInitializer
    {
        private const int OldPasswordMaxLength = 50;

        public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
        {
            var users = services.GetRequiredService<IService<Kullanici>>();
            var roles = services.GetRequiredService<IService<Rol>>();
            var hasher = services.GetRequiredService<IPasswordHasher<Kullanici>>();

            foreach (var name in new[] { "Admin", "User", "Customer" })
            {
                if (await roles.GetAsync(r => r.Adi == name) is null)
                {
                    await roles.AddAsync(new Rol { Adi = name });
                }
            }
            await roles.SaveAsync();

            // Eski kayıtlardaki düz metin şifreleri bir kez hash'e çevirir (hash 84 karakterdir).
            foreach (var user in await users.GetAllAsync(k => k.Sifre.Length <= OldPasswordMaxLength))
            {
                user.Sifre = hasher.HashPassword(user, user.Sifre);
            }
            await users.SaveAsync();

            // Boş veritabanına örnek kayıt ekler (yalnızca appsettings.Development.json içinde açık).
            if (configuration.GetValue<bool>("SampleData"))
            {
                await SampleData.AddAsync(services);
            }

            // İlk yönetici koddan değil, User Secrets içindeki AdminSeed bölümünden gelir.
            var email = configuration["AdminSeed:Email"];
            var password = configuration["AdminSeed:Password"];
            var adminRole = await roles.GetAsync(r => r.Adi == "Admin");
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)
                || await users.GetAsync(k => k.RolId == adminRole.Id) is not null)
            {
                return;
            }

            var admin = new Kullanici { Adi = "Admin", Soyadi = "Admin", KullaniciAdi = "admin", Email = email, AktifMi = true, RolId = adminRole.Id };
            admin.Sifre = hasher.HashPassword(admin, password);
            await users.AddAsync(admin);
            await users.SaveAsync();
        }
    }
}
