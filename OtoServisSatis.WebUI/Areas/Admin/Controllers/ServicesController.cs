using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class ServicesController : Controller
    {
        private readonly IService<Servis> _service;
        private readonly IService<Randevu> _serviceRandevu;

        public ServicesController(IService<Servis> service, IService<Randevu> serviceRandevu)
        {
            _serviceRandevu = serviceRandevu;
            _service = service;
        }

        // GET: ServicesController
        public async Task<ActionResult> Index()
        {
            var model = await _service.GetAllAsync();
            return View(model);
        }

        // GET: ServicesController/Create
        public async Task<ActionResult> Create(int? randevuId)
        {
            if (randevuId is null)
            {
                // Elle kayıt açmadan önce bekleyen onaylı randevular önerilir.
                ViewBag.OnayliRandevular = (await _serviceRandevu.GetAllAsync(r => r.Durum == RandevuDurumu.Onaylandi)).OrderBy(r => r.Tarih).ToList();
                return View();
            }

            var randevu = await _serviceRandevu.FindAsync(randevuId.Value);
            if (randevu is null)
            {
                return NotFound();
            }
            if (randevu.Durum != RandevuDurumu.Onaylandi)
            {
                return RandevuyaDon();
            }

            ViewBag.RandevuId = randevu.Id;
            var arac = randevu.AracBilgisi.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            return View(new Servis
            {
                ServiseGelisTarihi = DateTime.Today.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute),
                AracPlaka = randevu.AracPlaka,
                Marka = arac.ElementAtOrDefault(0) ?? "",
                Model = arac.ElementAtOrDefault(1),
                AracSorunu = randevu.Sorun,
                Notlar = $"Randevu: {randevu.Tarih:dd.MM.yyyy HH.mm}"
            });
        }

        // POST: ServicesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Servis servis, int? randevuId)
        {
            Randevu? randevu = null;
            if (randevuId is not null)
            {
                randevu = await _serviceRandevu.FindAsync(randevuId.Value);
                if (randevu is null)
                {
                    return NotFound();
                }
                if (randevu.Durum != RandevuDurumu.Onaylandi)
                {
                    return RandevuyaDon();
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (randevu is not null)
                    {
                        // Servis kaydı ve randevunun durumu aynı anda kaydedilir.
                        randevu.Durum = RandevuDurumu.ServiseAlindi;
                        randevu.Servis = servis;
                    }
                    await _service.AddAsync(servis);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("","Kaydedilemedi, bilgileri kontrol edip yeniden dene.");
                }
            }
            ViewBag.RandevuId = randevuId;
            return View(servis);
        }

        private RedirectToActionResult RandevuyaDon()
        {
            TempData["Mesaj"] = "Servis kaydı yalnızca onaylanmış randevudan ve bir kez açılabilir.";
            return RedirectToAction("Index", "Appointments");
        }

        // GET: ServicesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            return model is null ? NotFound() : View(model);
        }

        // POST: ServicesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Servis servis)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _service.Update(servis);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Kaydedilemedi, bilgileri kontrol edip yeniden dene.");
                }
            }
            return View(servis);
        }

        // GET: ServicesController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var model = await _service.FindAsync(id);
            return model is null ? NotFound() : View(model);
        }

        // POST: ServicesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Servis form)
        {
            var kayit = await _service.FindAsync(id);
            if (kayit is null)
            {
                return NotFound();
            }
            // Kayıt silinirse randevu yeniden "Onaylandı" olur, servis kaydı tekrar açılabilir.
            var randevu = await _serviceRandevu.GetAsync(r => r.ServisId == id);
            if (randevu is not null)
            {
                randevu.ServisId = null;
                randevu.Durum = RandevuDurumu.Onaylandi;
            }
            _service.Delete(kayit);
            await _service.SaveAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
