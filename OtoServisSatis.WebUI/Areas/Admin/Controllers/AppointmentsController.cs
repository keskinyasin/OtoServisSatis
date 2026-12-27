using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class AppointmentsController : Controller
    {
        private readonly IService<Randevu> _service;
        private readonly IUserService _serviceKullanici;

        public AppointmentsController(IService<Randevu> service, IUserService serviceKullanici)
        {
            _service = service;
            _serviceKullanici = serviceKullanici;
        }

        public async Task<IActionResult> Index()
        {
            var randevular = await _service.GetAllAsync();
            var kullanicilar = await _serviceKullanici.GetCustomList();
            foreach (var randevu in randevular)
            {
                randevu.Kullanici = kullanicilar.FirstOrDefault(k => k.Id == randevu.KullaniciId);
            }

            // Önce bekleyenler, sonra yakın tarihliler.
            return View(randevular.OrderBy(r => r.Durum != RandevuDurumu.Bekliyor).ThenBy(r => r.Tarih).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Onayla(int id) => DurumuDegistirAsync(id, RandevuDurumu.Onaylandi, "Randevu onaylandı.");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Reddet(int id) => DurumuDegistirAsync(id, RandevuDurumu.Reddedildi, "Randevu reddedildi, saat yeniden boşa çıktı.");

        private async Task<IActionResult> DurumuDegistirAsync(int id, RandevuDurumu yeniDurum, string mesaj)
        {
            var randevu = await _service.FindAsync(id);
            if (randevu is null)
            {
                return NotFound();
            }

            // Sonuçlanmış bir randevu ikinci kez değiştirilemez.
            if (randevu.Durum != RandevuDurumu.Bekliyor)
            {
                TempData["Mesaj"] = "Bu randevu daha önce sonuçlandırılmış.";
                return RedirectToAction(nameof(Index));
            }

            randevu.Durum = yeniDurum;
            await _service.SaveAsync();
            TempData["Mesaj"] = mesaj;
            return RedirectToAction(nameof(Index));
        }
    }
}
