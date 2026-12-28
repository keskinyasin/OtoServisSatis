using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtoServisSatis.Entities;
using OtoServisSatis.Tests.Sahte;
using OtoServisSatis.WebUI.Areas.Admin.Controllers;
using OtoServisSatis.WebUI.Controllers;
using OtoServisSatis.WebUI.Models;
using OtoServisSatis.WebUI.Utils;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace OtoServisSatis.Tests
{
    public class RandevuTestleri
    {
        private readonly SahteServis<Randevu> _randevular = new();

        private static RandevuViewModel Istek(DateTime gun, int saat = 10) => new()
        {
            Gun = gun, Saat = saat, AracPlaka = "00 orn 01", AracBilgisi = "Renault Clio", Sorun = "Fren sesi"
        };

        // Testler hangi gün çalışırsa çalışsın geçerli bir gelecek gün verir.
        private static DateTime Sonraki(DayOfWeek gun)
        {
            var tarih = DateTime.Today.AddDays(1);
            while (tarih.DayOfWeek != gun)
            {
                tarih = tarih.AddDays(1);
            }
            return tarih;
        }

        private static List<ValidationResult> Dogrula(RandevuViewModel model)
        {
            var hatalar = new List<ValidationResult>();
            Validator.TryValidateObject(model, new ValidationContext(model), hatalar, validateAllProperties: true);
            return hatalar;
        }

        [Fact]
        public async Task Bos_saate_randevu_alinir_ve_onay_bekler()
        {
            await new RandevuController(_randevular).Hazirla(kullaniciId: 7).Index(Istek(Sonraki(DayOfWeek.Monday)));

            var randevu = Assert.Single(_randevular.Kayitlar);
            Assert.Equal(7, randevu.KullaniciId);
            Assert.Equal(RandevuDurumu.Bekliyor, randevu.Durum);
        }

        [Theory]
        [InlineData(RandevuDurumu.Bekliyor, 1)]
        [InlineData(RandevuDurumu.Onaylandi, 1)]
        [InlineData(RandevuDurumu.ServiseAlindi, 1)]
        [InlineData(RandevuDurumu.Reddedildi, 2)]
        [InlineData(RandevuDurumu.IptalEdildi, 2)]
        public async Task Dolu_saate_randevu_alinamaz_reddedilen_saat_bosalir(RandevuDurumu mevcutDurum, int beklenenKayit)
        {
            var gun = Sonraki(DayOfWeek.Monday);
            _randevular.Add(new Randevu { Tarih = gun.AddHours(10), Durum = mevcutDurum });

            await new RandevuController(_randevular).Hazirla().Index(Istek(gun));

            Assert.Equal(beklenenKayit, _randevular.Kayitlar.Count);
        }

        [Fact]
        public void Hafta_ici_gecerli_pazar_gecersizdir()
        {
            Assert.Empty(Dogrula(Istek(Sonraki(DayOfWeek.Monday))));
            Assert.Contains(Dogrula(Istek(Sonraki(DayOfWeek.Sunday))), h => h.ErrorMessage!.Contains("Pazar"));
        }

        [Fact]
        public void Gecmise_randevu_alinamaz()
        {
            Assert.Contains(Dogrula(Istek(DateTime.Today.AddDays(-1))), h => h.ErrorMessage!.Contains("Geçmiş"));
        }

        [Fact]
        public async Task Bekleyen_randevu_onaylanir()
        {
            _randevular.Add(new Randevu());

            await new AppointmentsController(_randevular, new SahteKullaniciServisi()).Hazirla().Onayla(1);

            Assert.Equal(RandevuDurumu.Onaylandi, _randevular.Kayitlar[0].Durum);
            Assert.Equal(1, _randevular.KayitSayaci);
        }

        [Fact]
        public async Task Sonuclanmis_randevu_yeniden_degistirilemez()
        {
            _randevular.Add(new Randevu { Durum = RandevuDurumu.Onaylandi });

            await new AppointmentsController(_randevular, new SahteKullaniciServisi()).Hazirla().Reddet(1);

            Assert.Equal(RandevuDurumu.Onaylandi, _randevular.Kayitlar[0].Durum);
            Assert.Equal(0, _randevular.KayitSayaci);
        }

        [Fact]
        public async Task Uye_bekleyen_randevusunu_iptal_eder()
        {
            _randevular.Add(new Randevu { KullaniciId = 7 });

            await new RandevuController(_randevular).Hazirla(kullaniciId: 7).Iptal(1);

            Assert.Equal(RandevuDurumu.IptalEdildi, _randevular.Kayitlar[0].Durum);
        }

        [Fact]
        public async Task Uye_baskasinin_randevusunu_iptal_edemez()
        {
            _randevular.Add(new Randevu { KullaniciId = 7 });

            var sonuc = await new RandevuController(_randevular).Hazirla(kullaniciId: 8).Iptal(1);

            Assert.IsType<NotFoundResult>(sonuc);
            Assert.Equal(RandevuDurumu.Bekliyor, _randevular.Kayitlar[0].Durum);
        }

        [Fact]
        public async Task Ayni_anda_gelen_ikinci_istek_dolu_saat_mesaji_alir()
        {
            _randevular.KayitHatasi = new DbUpdateException("Benzersiz indeks");
            var controller = new RandevuController(_randevular).Hazirla();

            var sonuc = await controller.Index(Istek(Sonraki(DayOfWeek.Monday)));

            Assert.IsType<ViewResult>(sonuc);
            Assert.False(controller.ModelState.IsValid);
        }

        [Theory]
        [InlineData(RandevuDurumu.Onaylandi, RandevuDurumu.ServiseAlindi, 1)]
        [InlineData(RandevuDurumu.Bekliyor, RandevuDurumu.Bekliyor, 0)]
        [InlineData(RandevuDurumu.ServiseAlindi, RandevuDurumu.ServiseAlindi, 0)]
        public async Task Servis_kaydi_yalnizca_onayli_randevudan_bir_kez_acilir(RandevuDurumu once, RandevuDurumu sonra, int beklenenServis)
        {
            _randevular.Add(new Randevu { Durum = once });
            var servisler = new SahteServis<Servis>();

            await new ServicesController(servisler, _randevular).Hazirla().Create(new Servis(), randevuId: 1);

            Assert.Equal(sonra, _randevular.Kayitlar[0].Durum);
            Assert.Equal(beklenenServis, servisler.Kayitlar.Count);
        }

        [Fact]
        public void Uye_servis_kaydindaki_teslim_tarihini_gorur()
        {
            var randevu = new Randevu { Durum = RandevuDurumu.ServiseAlindi, Servis = new Servis() };
            Assert.Contains("belli olunca", randevu.UyeAciklamasi());

            randevu.Servis.ServistenCikisTarihi = new DateTime(2027, 1, 7);
            Assert.Contains("07.01.2027", randevu.UyeAciklamasi());
        }

        [Fact]
        public async Task Servis_kaydi_silinince_randevu_yeniden_onayli_olur()
        {
            var servisler = new SahteServis<Servis>(new Servis { Id = 3 });
            _randevular.Add(new Randevu { Durum = RandevuDurumu.ServiseAlindi, ServisId = 3 });

            await new ServicesController(servisler, _randevular).Hazirla().Delete(3, new Servis());

            Assert.Empty(servisler.Kayitlar);
            Assert.Null(_randevular.Kayitlar[0].ServisId);
            Assert.Equal(RandevuDurumu.Onaylandi, _randevular.Kayitlar[0].Durum);
        }

        [Fact]
        public async Task Olmayan_randevu_404_doner()
        {
            var sonuc = await new AppointmentsController(_randevular, new SahteKullaniciServisi()).Hazirla().Onayla(99);

            Assert.IsType<NotFoundResult>(sonuc);
        }
    }
}
