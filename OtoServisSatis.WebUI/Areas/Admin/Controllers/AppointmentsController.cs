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

        // TODO: Onayla

        // TODO: Reddet
    }
}
