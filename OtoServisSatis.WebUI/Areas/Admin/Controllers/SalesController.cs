using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class SalesController : Controller
    {
        private readonly IService<Satis> _service;
        private readonly ICarService _serviceArac;
        private readonly IService<Musteri> _serviceMusteri;
        private readonly IService<Talep> _serviceTalep;

        public SalesController(IService<Satis> service, ICarService serviceArac, IService<Musteri> serviceMusteri, IService<Talep> serviceTalep)
        {
            _service = service;
            _serviceArac = serviceArac;
            _serviceMusteri = serviceMusteri;
            _serviceTalep = serviceTalep;
        }

        // GET: SalesController
        public async Task<IActionResult> Index()
        {
            var model = await _service.GetAllAsync();
            var araclar = await _serviceArac.GetAllAsync();
            var musteriler = await _serviceMusteri.GetAllAsync();
            foreach (var satis in model)
            {
                satis.Arac = araclar.FirstOrDefault(a => a.Id == satis.AracId);
                satis.Musteri = musteriler.FirstOrDefault(m => m.Id == satis.MusteriId);
            }
            return View(model);
        }

        // GET: SalesController/Create
        public async Task<IActionResult> Create(int? talepId)
        {
            await ListeleriDoldurAsync();
            var satis = new Satis { SatisTarihi = DateTime.Today };
            if (talepId is not null)
            {
                var talep = await _serviceTalep.FindAsync(talepId.Value);
                if (talep is null)
                {
                    return NotFound();
                }
                var arac = await _serviceArac.FindAsync(talep.AracId);
                if (!Acik(talep) || arac is null || !arac.SatistaMi)
                {
                    return TalepleDon();
                }
                ViewBag.TalepId = talep.Id;
                satis.AracId = talep.AracId;
                satis.MusteriId = talep.MusteriId;
                satis.SatisFiyati = arac.Fiyati;
            }
            return View(satis);
        }

        // POST: SalesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Satis satis, int? talepId)
        {
            Talep? talep = null;
            if (talepId is not null)
            {
                talep = await _serviceTalep.FindAsync(talepId.Value);
                if (talep is null)
                {
                    return NotFound();
                }
                if (!Acik(talep))
                {
                    return TalepleDon();
                }
                ViewBag.TalepId = talep.Id;
                // Talebin aracı ve müşterisi formdan değiştirilemez.
                satis.AracId = talep.AracId;
                satis.MusteriId = talep.MusteriId;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var arac = await _serviceArac.FindAsync(satis.AracId);
                    if (arac is null || !arac.SatistaMi)
                    {
                        ModelState.AddModelError("", "Bu araç satışta değil!");
                    }
                    else
                    {
                        // Satış ve araç durumu aynı anda kaydedilir.
                        arac.SatistaMi = false;
                        if (talep is not null)
                        {
                            talep.Durum = TalepDurumu.Satildi;
                            talep.Satis = satis;
                        }
                        await _service.AddAsync(satis);
                        await _service.SaveAsync();
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                    ModelState.AddModelError("","Kaydedilemedi, bilgileri kontrol edip yeniden dene.");
                }
            }
            await ListeleriDoldurAsync();
            return View(satis);
        }

        // GET: SalesController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            if (model is null)
            {
                return NotFound();
            }
            await ListeleriDoldurAsync(model.AracId);
            return View(model);
        }

        // POST: SalesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Satis satis)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var kayit = await _service.FindAsync(id);
                    var yeniArac = await _serviceArac.FindAsync(satis.AracId);
                    if (kayit is null || yeniArac is null)
                    {
                        return NotFound();
                    }
                    if (kayit.AracId != satis.AracId && !yeniArac.SatistaMi)
                    {
                        ModelState.AddModelError("", "Bu araç satışta değil!");
                    }
                    else
                    {
                        // Araç değiştiyse eskisi yeniden satışa çıkar.
                        if (kayit.AracId != satis.AracId)
                        {
                            var eskiArac = await _serviceArac.FindAsync(kayit.AracId);
                            if (eskiArac is not null)
                            {
                                eskiArac.SatistaMi = true;
                            }
                        }
                        yeniArac.SatistaMi = false;
                        kayit.AracId = satis.AracId;
                        kayit.MusteriId = satis.MusteriId;
                        kayit.SatisFiyati = satis.SatisFiyati;
                        kayit.SatisTarihi = satis.SatisTarihi;
                        await _service.SaveAsync();
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                    ModelState.AddModelError("","Kaydedilemedi, bilgileri kontrol edip yeniden dene.");
                }
            }
            await ListeleriDoldurAsync(satis.AracId);
            return View(satis);
        }

        // GET: SalesController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _service.FindAsync(id);
            return model is null ? NotFound() : View(model);
        }

        // POST: SalesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Satis satis)
        {
            var kayit = await _service.FindAsync(id);
            if (kayit is null)
            {
                return NotFound();
            }

            // Satış iptal edilince araç yeniden satışa çıkar.
            var arac = await _serviceArac.FindAsync(kayit.AracId);
            if (arac is not null)
            {
                arac.SatistaMi = true;
            }
            // Satış bir talepten geldiyse talep yeniden görüşmeye açılır.
            var talep = await _serviceTalep.GetAsync(t => t.SatisId == id);
            if (talep is not null)
            {
                talep.SatisId = null;
                talep.Durum = TalepDurumu.Gorusuluyor;
            }
            _service.Delete(kayit);
            await _service.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        private static bool Acik(Talep talep) => talep.Durum is TalepDurumu.Yeni or TalepDurumu.Gorusuluyor;

        private RedirectToActionResult TalepleDon()
        {
            TempData["Mesaj"] = "Bu talep satışa çevrilemez: talep kapanmış ya da araç satılmış.";
            return RedirectToAction("Index", "Requests");
        }

        // Satıştaki araçları (düzenlemede satılan aracı da) ve müşterileri listeler.
        private async Task ListeleriDoldurAsync(int? seciliAracId = null)
        {
            var araclar = await _serviceArac.GetCustomCarList(a => a.SatistaMi || a.Id == seciliAracId);
            var musteriler = await _serviceMusteri.GetAllAsync();
            ViewBag.AracId = new SelectList(araclar.Select(a => new { a.Id, Ad = $"{a.Marka?.Adi} {a.Modeli} ({a.ModelYili})" }), "Id", "Ad");
            ViewBag.MusteriId = new SelectList(musteriler.Select(m => new { m.Id, Ad = $"{m.Adi} {m.Soyadi}" }), "Id", "Ad");
        }
    }
}
