using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Models;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class MainController : Controller
    {
        private readonly ICarService _serviceArac;
        private readonly IService<Musteri> _serviceMusteri;
        private readonly IService<Satis> _serviceSatis;
        private readonly IService<Servis> _serviceServis;
        private readonly IService<Talep> _serviceTalep;
        private readonly IService<Randevu> _serviceRandevu;

        public MainController(ICarService serviceArac, IService<Musteri> serviceMusteri, IService<Satis> serviceSatis, IService<Servis> serviceServis, IService<Talep> serviceTalep, IService<Randevu> serviceRandevu)
        {
            _serviceArac = serviceArac;
            _serviceMusteri = serviceMusteri;
            _serviceSatis = serviceSatis;
            _serviceServis = serviceServis;
            _serviceTalep = serviceTalep;
            _serviceRandevu = serviceRandevu;
        }

        public async Task<IActionResult> Index()
        {
            var araclar = await _serviceArac.GetCustomCarList();
            var musteriler = await _serviceMusteri.GetAllAsync();
            var satislar = await _serviceSatis.GetAllAsync();
            var servisler = await _serviceServis.GetAllAsync();

            var simdi = DateTime.Now;
            var buAy = satislar.Where(s => s.SatisTarihi.Year == simdi.Year && s.SatisTarihi.Month == simdi.Month).ToList();
            var sonSatislar = satislar.OrderByDescending(s => s.SatisTarihi).Take(5).ToList();
            foreach (var satis in sonSatislar)
            {
                satis.Arac = araclar.FirstOrDefault(a => a.Id == satis.AracId);
                satis.Musteri = musteriler.FirstOrDefault(m => m.Id == satis.MusteriId);
            }

            return View(new AdminHomeViewModel
            {
                YeniTalep = (await _serviceTalep.GetAllAsync(t => t.Durum == TalepDurumu.Yeni)).Count,
                BekleyenRandevu = (await _serviceRandevu.GetAllAsync(r => r.Durum == RandevuDurumu.Bekliyor)).Count,
                SatistakiArac = araclar.Count(a => a.SatistaMi),
                Musteri = musteriler.Count,
                BuAykiSatis = buAy.Count,
                BuAykiCiro = buAy.Sum(s => s.SatisFiyati),
                ServistekiArac = servisler.Count(s => s.ServiseGelisTarihi <= simdi && (s.ServistenCikisTarihi == null || s.ServistenCikisTarihi > simdi)),
                SonSatislar = sonSatislar,
                SonServisler = servisler.OrderByDescending(s => s.ServiseGelisTarihi).Take(5).ToList()
            });
        }

        public async Task<IActionResult> Ara(string? q)
        {
            q = q?.Trim();
            ViewData["Arama"] = q;
            var model = new AdminAramaViewModel();
            if (!string.IsNullOrEmpty(q))
            {
                model.Araclar = await _serviceArac.GetCustomCarList(a => a.Marka.Adi.Contains(q) || a.Modeli.Contains(q) || a.KasaTipi.Contains(q));
                model.Musteriler = await _serviceMusteri.GetAllAsync(m => (m.Adi + " " + m.Soyadi).Contains(q) || m.Email.Contains(q) || (m.Telefon != null && m.Telefon.Contains(q)));
                model.Servisler = await _serviceServis.GetAllAsync(s => s.AracPlaka.Contains(q) || s.Marka.Contains(q) || (s.Model != null && s.Model.Contains(q)));
            }
            return View(model);
        }
    }
}
