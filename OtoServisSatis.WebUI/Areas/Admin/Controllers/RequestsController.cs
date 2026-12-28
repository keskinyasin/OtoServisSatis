using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class RequestsController : Controller
    {
        private readonly IService<Talep> _service;
        private readonly ICarService _serviceArac;
        private readonly IService<Musteri> _serviceMusteri;

        public RequestsController(IService<Talep> service, ICarService serviceArac, IService<Musteri> serviceMusteri)
        {
            _service = service;
            _serviceArac = serviceArac;
            _serviceMusteri = serviceMusteri;
        }

        public async Task<IActionResult> Index()
        {
            var talepler = await _service.GetAllAsync();
            var araclar = await _serviceArac.GetCustomCarList();
            var musteriler = await _serviceMusteri.GetAllAsync();
            foreach (var talep in talepler)
            {
                talep.Arac = araclar.FirstOrDefault(a => a.Id == talep.AracId);
                talep.Musteri = musteriler.FirstOrDefault(m => m.Id == talep.MusteriId);
            }

            // Önce açık talepler (yeni, görüşülüyor), her grupta en yeni üstte.
            return View(talepler.OrderBy(t => t.Durum).ThenByDescending(t => t.Tarih).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Gorus(int id) => DurumuDegistirAsync(id, TalepDurumu.Gorusuluyor, "Talep görüşülüyor olarak işaretlendi.");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Kapat(int id) => DurumuDegistirAsync(id, TalepDurumu.Kapandi, "Talep kapatıldı.");

        private async Task<IActionResult> DurumuDegistirAsync(int id, TalepDurumu yeniDurum, string mesaj)
        {
            var talep = await _service.FindAsync(id);
            if (talep is null)
            {
                return NotFound();
            }

            // "Satıldı" yalnızca satış kaydıyla değişir, elle değiştirilemez.
            if (talep.Durum == TalepDurumu.Satildi)
            {
                TempData["Mesaj"] = "Satışa dönüşmüş talep değiştirilemez.";
                return RedirectToAction(nameof(Index));
            }

            talep.Durum = yeniDurum;
            await _service.SaveAsync();
            TempData["Mesaj"] = mesaj;
            return RedirectToAction(nameof(Index));
        }
    }
}
