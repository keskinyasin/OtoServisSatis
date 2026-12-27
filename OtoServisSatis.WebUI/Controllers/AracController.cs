using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Models;

namespace OtoServisSatis.WebUI.Controllers
{
    public class AracController : Controller
    {
        private readonly ICarService _serviceArac;
        private readonly IService<Musteri> _serviceMusteri;

        public AracController(ICarService serviceArac, IService<Musteri> serviceMusteri)
        {
            _serviceArac = serviceArac;
            _serviceMusteri = serviceMusteri;
        }

        public async Task<IActionResult> Index(int id)
        {
            var model = await _serviceArac.GetCustomCar(id);
            return model is null ? NotFound() : View(model);
        }
        [Route("tum-araclarimiz")]
        public async Task<IActionResult> List()
        {
            var model = await _serviceArac.GetCustomCarList(c=>c.SatistaMi);
            return View(model);
        }
        public async Task<IActionResult> Ara(string? q)
        {
            q = q?.Trim();
            ViewData["Arama"] = q;
            var model = await _serviceArac.GetCustomCarList(c => c.SatistaMi && (string.IsNullOrEmpty(q) || c.Marka.Adi.Contains(q) || c.KasaTipi.Contains(q) || c.Modeli.Contains(q)));
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BilgiAl(BilgiTalebiViewModel talep)
        {
            var arac = await _serviceArac.GetCustomCar(talep.AracId);
            if (arac is null || !arac.SatistaMi)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    await _serviceMusteri.AddAsync(new Musteri
                    {
                        Adi = talep.Adi,
                        Soyadi = talep.Soyadi,
                        Email = talep.Email,
                        Telefon = talep.Telefon,
                        Notlar = talep.Notlar,
                        AracId = talep.AracId,
                        // Bilgi isteyen ziyaretçiden kimlik numarası istenmez.
                        TcNo = ""
                    });
                    await _serviceMusteri.SaveAsync();
                    TempData["Mesaj"] = "Talebini aldık. En kısa sürede sana ulaşacağız.";
                    return RedirectToAction(nameof(Index), new { id = talep.AracId });
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Talep gönderilemedi, biraz sonra yeniden dene.");
                }
            }
            ViewBag.BilgiTalebi = talep;
            return View(nameof(Index), arac);
        }
    }
}
