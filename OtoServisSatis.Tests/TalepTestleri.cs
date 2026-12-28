using OtoServisSatis.Entities;
using OtoServisSatis.Tests.Sahte;
using OtoServisSatis.WebUI.Areas.Admin.Controllers;
using OtoServisSatis.WebUI.Controllers;
using OtoServisSatis.WebUI.Models;
using Xunit;

namespace OtoServisSatis.Tests
{
    public class TalepTestleri
    {
        private readonly SahteServis<Talep> _talepler = new();
        private readonly SahteServis<Musteri> _musteriler = new();

        [Fact]
        public async Task Ayni_eposta_iki_talep_birakirsa_tek_musteri_olusur()
        {
            var araclar = new SahteAracServisi(new Arac { Id = 5, SatistaMi = true });
            var controller = new AracController(araclar, _musteriler, new SahteServis<Marka>(), _talepler).Hazirla();
            var istek = new BilgiTalebiViewModel { AracId = 5, Tur = TalepTuru.SatinAlma, Adi = "Ada", Soyadi = "Örnek", Email = "ada@example.com", Telefon = "0" };

            await controller.BilgiAl(istek);
            await controller.BilgiAl(istek);

            Assert.Single(_musteriler.Kayitlar);
            Assert.Equal(2, _talepler.Kayitlar.Count);
            Assert.Equal(TalepTuru.SatinAlma, _talepler.Kayitlar[0].Tur);
        }

        [Fact]
        public async Task Satilmis_talep_kapatilamaz()
        {
            _talepler.Add(new Talep { Durum = TalepDurumu.Satildi });

            await new RequestsController(_talepler, new SahteAracServisi(), _musteriler).Hazirla().Kapat(1);

            Assert.Equal(TalepDurumu.Satildi, _talepler.Kayitlar[0].Durum);
        }
    }
}
