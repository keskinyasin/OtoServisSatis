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
        private readonly IService<Marka> _serviceMarka;

        public AracController(ICarService serviceArac, IService<Musteri> serviceMusteri, IService<Marka> serviceMarka)
        {
            _serviceArac = serviceArac;
            _serviceMusteri = serviceMusteri;
            _serviceMarka = serviceMarka;
        }

        public async Task<IActionResult> Index(int id)
        {
            var model = await _serviceArac.GetCustomCar(id);
            return model is null ? NotFound() : View(model);
        }
        [Route("tum-araclarimiz")]
        public async Task<IActionResult> List(int? marka, int? enFazla, string? sirala)
        {
            var araclar = await _serviceArac.GetCustomCarList(c => c.SatistaMi
                && (marka == null || c.MarkaId == marka)
                && (enFazla == null || c.Fiyati <= enFazla));

            return View(new AracListesiViewModel
            {
                Araclar = (sirala switch
                {
                    "ucuz" => araclar.OrderBy(a => a.Fiyati),
                    "pahali" => araclar.OrderByDescending(a => a.Fiyati),
                    _ => araclar.OrderByDescending(a => a.ModelYili)
                }).ToList(),
                Markalar = (await _serviceMarka.GetAllAsync()).OrderBy(m => m.Adi).ToList(),
                Marka = marka,
                EnFazla = enFazla,
                Sirala = sirala
            });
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
                        AracId = talep.AracId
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
