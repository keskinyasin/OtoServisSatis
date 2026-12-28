using Microsoft.AspNetCore.Identity;
using OtoServisSatis.Entities;
using OtoServisSatis.Tests.Sahte;
using OtoServisSatis.WebUI.Areas.Admin.Controllers;
using Xunit;

namespace OtoServisSatis.Tests
{
    public class SilmeTestleri
    {
        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        public async Task Yonetici_kendi_hesabini_silemez(int silinecekId, int kalanKayit)
        {
            var kullanicilar = new SahteKullaniciServisi();
            kullanicilar.Add(new Kullanici { Adi = "Yönetici" });
            kullanicilar.Add(new Kullanici { Adi = "Üye" });
            var controller = new UsersController(kullanicilar, new SahteServis<Rol>(), new PasswordHasher<Kullanici>()).Hazirla(kullaniciId: 1);

            await controller.Delete(silinecekId, new Kullanici());

            Assert.Equal(kalanKayit, kullanicilar.Kayitlar.Count);
        }

        [Theory]
        [InlineData("Admin", 1)]
        [InlineData("Stajyer", 0)]
        public async Task Sistem_rolu_silinemez(string rolAdi, int kalanKayit)
        {
            var roller = new SahteServis<Rol>(new Rol { Id = 1, Adi = rolAdi });

            await new RolesController(roller, new SahteServis<Kullanici>()).Hazirla().Delete(1, new Rol());

            Assert.Equal(kalanKayit, roller.Kayitlar.Count);
        }

        [Fact]
        public async Task Araci_olan_marka_silinemez()
        {
            var markalar = new SahteServis<Marka>(new Marka { Id = 1, Adi = "Renault" });
            var araclar = new SahteServis<Arac>(new Arac { Id = 1, MarkaId = 1 });

            await new BrandsController(markalar, araclar).Hazirla().Delete(1, new Marka());

            Assert.Single(markalar.Kayitlar);
        }
    }
}
