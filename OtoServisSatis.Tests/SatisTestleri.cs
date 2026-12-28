using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Tests.Sahte;
using OtoServisSatis.WebUI.Areas.Admin.Controllers;
using Xunit;

namespace OtoServisSatis.Tests
{
    public class SatisTestleri
    {
        private readonly SahteServis<Satis> _satislar = new();
        private readonly SahteServis<Talep> _talepler = new();
        private readonly SahteServis<Musteri> _musteriler = new(new Musteri { Id = 1, Adi = "Deniz", Soyadi = "Örnek" });

        private SalesController Controller(SahteAracServisi araclar) =>
            new SalesController(_satislar, araclar, _musteriler, _talepler).Hazirla();

        [Fact]
        public async Task Satilan_arac_satistan_kalkar()
        {
            var arac = new Arac { Id = 5, SatistaMi = true };

            var sonuc = await Controller(new SahteAracServisi(arac)).Create(new Satis { AracId = 5, MusteriId = 1 }, talepId: null);

            Assert.IsType<RedirectToActionResult>(sonuc);
            Assert.False(arac.SatistaMi);
            Assert.Single(_satislar.Kayitlar);
        }

        [Fact]
        public async Task Satilmis_arac_ikinci_kez_satilamaz()
        {
            var controller = Controller(new SahteAracServisi(new Arac { Id = 5, SatistaMi = false }));

            var sonuc = await controller.Create(new Satis { AracId = 5, MusteriId = 1 }, talepId: null);

            Assert.IsType<ViewResult>(sonuc);
            Assert.False(controller.ModelState.IsValid);
            Assert.Empty(_satislar.Kayitlar);
        }

        [Fact]
        public async Task Satis_silinince_arac_yeniden_satisa_cikar()
        {
            var arac = new Arac { Id = 5, SatistaMi = false };
            _satislar.Add(new Satis { AracId = 5, MusteriId = 1 });

            await Controller(new SahteAracServisi(arac)).Delete(1, new Satis());

            Assert.True(arac.SatistaMi);
            Assert.Empty(_satislar.Kayitlar);
        }

        [Fact]
        public async Task Talep_satisa_cevrilir_satis_silinince_yeniden_acilir()
        {
            var arac = new Arac { Id = 5, SatistaMi = true };
            _talepler.Add(new Talep { AracId = 5, MusteriId = 1 });
            var controller = Controller(new SahteAracServisi(arac));

            // Formda başka bir araç gönderilse bile talebin aracı satılır.
            await controller.Create(new Satis { AracId = 99, MusteriId = 99 }, talepId: 1);

            var talep = _talepler.Kayitlar[0];
            Assert.Equal(5, Assert.Single(_satislar.Kayitlar).AracId);
            Assert.Equal(TalepDurumu.Satildi, talep.Durum);
            Assert.False(arac.SatistaMi);

            talep.SatisId = 1; // Gerçekte bu değeri Entity Framework doldurur.
            await controller.Delete(1, new Satis());

            Assert.Equal(TalepDurumu.Gorusuluyor, talep.Durum);
            Assert.True(arac.SatistaMi);
        }

        [Theory]
        [InlineData(TalepDurumu.Kapandi)]
        [InlineData(TalepDurumu.Satildi)]
        public async Task Kapanmis_talep_satisa_cevrilemez(TalepDurumu durum)
        {
            _talepler.Add(new Talep { AracId = 5, MusteriId = 1, Durum = durum });

            await Controller(new SahteAracServisi(new Arac { Id = 5, SatistaMi = true })).Create(new Satis(), talepId: 1);

            Assert.Empty(_satislar.Kayitlar);
        }
    }
}
