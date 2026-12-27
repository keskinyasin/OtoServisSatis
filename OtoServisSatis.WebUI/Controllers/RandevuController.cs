using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
                // Reddedilen randevunun saati yeniden boşa çıkar.
                var tarih = model.Tarih;
                var dolu = await _service.GetAsync(r => r.Tarih == tarih && r.Durum != RandevuDurumu.Reddedildi);
                if (dolu is null)
                {
                    await _service.AddAsync(new Randevu
                    {
                        KullaniciId = kullaniciId,
                        Tarih = tarih,
                        AracPlaka = model.AracPlaka.Trim().ToUpperInvariant(),
                        AracBilgisi = model.AracBilgisi,
                        Sorun = model.Sorun
                    });
                    await _service.SaveAsync();
                    TempData["Mesaj"] = "Randevu talebini aldık. Onaylanınca bu sayfada görürsün.";
                    return RedirectToAction("Index", "Account");
                }
                ModelState.AddModelError(nameof(model.Saat), "Bu saat dolu, başka bir saat seç!");
            }
            return View(model);
        }
    }
}
