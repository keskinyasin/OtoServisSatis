using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Models;
using System.Security.Claims;

namespace OtoServisSatis.WebUI.Controllers
{
    [Authorize(Policy = "CustomerPolicy")]
    public class RandevuController : Controller
    {
        private readonly IService<Randevu> _service;

        public RandevuController(IService<Randevu> service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(new RandevuViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RandevuViewModel model)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId))
            {
                return RedirectToAction("Logout", "Account");
            }
            if (ModelState.IsValid)
            {
                // Reddedilen ya da iptal edilen randevunun saati yeniden boşa çıkar.
                var tarih = model.Tarih;
                if (!await SaatDoluAsync(tarih))
                {
                    await _service.AddAsync(new Randevu
                    {
                        KullaniciId = kullaniciId,
                        Tarih = tarih,
                        AracPlaka = model.AracPlaka.Trim().ToUpperInvariant(),
                        AracBilgisi = model.AracBilgisi,
                        Sorun = model.Sorun
                    });
                    try
                    {
                        await _service.SaveAsync();
                        TempData["Mesaj"] = "Randevu talebini aldık. Durumunu aşağıdaki kutudan izleyebilirsin.";
                        return RedirectToAction("Index", "Account");
                    }
                    catch (DbUpdateException)
                    {
                        // İki üye aynı anda aynı saati istediyse benzersiz indeks ikincisini durdurur.
                        if (!await SaatDoluAsync(tarih))
                        {
                            throw;
                        }
                    }
                }
                ModelState.AddModelError(nameof(model.Saat), "Bu saat dolu, başka bir saat seç!");
            }
            return View(model);
        }

        // Formda gün seçilince dolu ve geçmiş saatler seçilemez hale gelir.
        [HttpGet]
        public async Task<IActionResult> DoluSaatler(DateTime gun)
        {
            var baslangic = gun.Date;
            var bitis = baslangic.AddDays(1);
            var randevular = await _service.GetAllAsync(r => r.Tarih >= baslangic && r.Tarih < bitis
                && r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi);
            var dolu = randevular.Select(r => r.Tarih.Hour);
            var gecmis = Enumerable.Range(RandevuViewModel.IlkSaat, RandevuViewModel.SonSaat - RandevuViewModel.IlkSaat + 1)
                .Where(saat => baslangic.AddHours(saat) <= DateTime.Now);
            return Json(dolu.Union(gecmis).Order());
        }

        private async Task<bool> SaatDoluAsync(DateTime tarih) =>
            await _service.GetAsync(r => r.Tarih == tarih
                && r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi) is not null;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Iptal(int id)
        {
            var randevu = await _service.FindAsync(id);
            // Başkasının randevusu da "yok" gibi davranır, var olduğu belli edilmez.
            if (randevu is null || randevu.KullaniciId.ToString() != User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                return NotFound();
            }

            if (randevu.Durum == RandevuDurumu.Bekliyor)
            {
                randevu.Durum = RandevuDurumu.IptalEdildi;
                await _service.SaveAsync();
                TempData["Mesaj"] = "Randevun iptal edildi.";
            }
            else
            {
                TempData["Mesaj"] = "Yalnızca bekleyen randevular iptal edilebilir.";
            }
            return RedirectToAction("Index", "Account");
        }
    }
}
