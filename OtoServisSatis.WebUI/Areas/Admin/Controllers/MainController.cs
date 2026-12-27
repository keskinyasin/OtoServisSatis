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

        public MainController(ICarService serviceArac, IService<Musteri> serviceMusteri, IService<Satis> serviceSatis, IService<Servis> serviceServis)
        {
            _serviceArac = serviceArac;
            _serviceMusteri = serviceMusteri;
            _serviceSatis = serviceSatis;
            _serviceServis = serviceServis;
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
                SatistakiArac = araclar.Count(a => a.SatistaMi),
                Musteri = musteriler.Count,
                BuAykiSatis = buAy.Count,
                BuAykiCiro = buAy.Sum(s => s.SatisFiyati),
                ServistekiArac = servisler.Count(s => s.ServiseGelisTarihi <= simdi && s.ServistenCikisTarihi > simdi),
                SonSatislar = sonSatislar,
                SonServisler = servisler.OrderByDescending(s => s.ServiseGelisTarihi).Take(5).ToList()
            });
        }
    }
}
