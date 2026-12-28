using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OtoServisSatis.Data;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Utils;

namespace OtoServisSatis.WebUI.Demo
{
    /// <summary>Demo veritabanını boşaltıp örnek kayıtlarla yeniden doldurur.</summary>
    public static class DemoVerisi
    {
        public static async Task SifirlaAsync(IServiceProvider services, IConfiguration configuration)
        {
            var db = services.GetRequiredService<DatabaseContext>();

            // Başka kayıtlara bağlı olanlar önce silinir.
            await db.Set<Talep>().ExecuteDeleteAsync();
            await db.Set<Randevu>().ExecuteDeleteAsync();
            await db.Set<Satis>().ExecuteDeleteAsync();
            await db.Set<Servis>().ExecuteDeleteAsync();
            await db.Set<Musteri>().ExecuteDeleteAsync();
            await db.Set<Arac>().ExecuteDeleteAsync();
            await db.Set<Marka>().ExecuteDeleteAsync();
            await db.Set<Slider>().ExecuteDeleteAsync();
            await db.Set<Kullanici>().ExecuteDeleteAsync();
            await db.Set<Rol>().ExecuteDeleteAsync();

            await DbInitializer.InitializeAsync(services, configuration);
            await SampleData.AddAsync(services);
            await HesaplariEkleAsync(services);
        }

        private static async Task HesaplariEkleAsync(IServiceProvider services)
        {
            var ayarlar = services.GetRequiredService<IOptions<DemoOptions>>().Value;
            var kullanicilar = services.GetRequiredService<IService<Kullanici>>();
            var roller = services.GetRequiredService<IService<Rol>>();
            var randevular = services.GetRequiredService<IService<Randevu>>();
            var hasher = services.GetRequiredService<IPasswordHasher<Kullanici>>();

            async Task<Kullanici> Ekle(string ad, string soyad, string email, string sifre, string rolAdi)
            {
                var rol = await roller.GetAsync(r => r.Adi == rolAdi);
                var kullanici = new Kullanici { Adi = ad, Soyadi = soyad, Email = email, AktifMi = true, RolId = rol.Id };
                kullanici.Sifre = hasher.HashPassword(kullanici, sifre);
                await kullanicilar.AddAsync(kullanici);
                await kullanicilar.SaveAsync();
                return kullanici;
            }

            await Ekle("Demo", "Yönetici", ayarlar.AdminEmail, ayarlar.AdminPassword, "Admin");
            var uye = await Ekle("Demo", "Üye", ayarlar.UyeEmail, ayarlar.UyePassword, "Customer");

            var gun = DateTime.Today.AddDays(1);
            if (gun.DayOfWeek == DayOfWeek.Sunday)
            {
                gun = gun.AddDays(1);
            }
            await randevular.AddAsync(new Randevu { KullaniciId = uye.Id, Tarih = gun.AddHours(10), AracPlaka = "00 ORN 05", AracBilgisi = "Toyota Corolla", Sorun = "Periyodik bakım", Durum = RandevuDurumu.Onaylandi });
            await randevular.AddAsync(new Randevu { KullaniciId = uye.Id, Tarih = gun.AddHours(14), AracPlaka = "00 ORN 06", AracBilgisi = "Ford Focus", Sorun = "Direksiyon titriyor" });
            await randevular.SaveAsync();
        }
    }
}
