using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Models;
using OtoServisSatis.WebUI.Utils;
using System.Security.Claims;

namespace OtoServisSatis.WebUI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IService<Kullanici> _service;
        private readonly IService<Rol> _serviceRol;
        private readonly IPasswordHasher<Kullanici> _hasher;
        private readonly IService<Randevu> _serviceRandevu;
        private readonly IService<Servis> _serviceServis;

        public AccountController(IService<Kullanici> service, IService<Rol> serviceRol, IPasswordHasher<Kullanici> hasher, IService<Randevu> serviceRandevu, IService<Servis> serviceServis)
        {
            _service = service;
            _serviceRol = serviceRol;
            _hasher = hasher;
            _serviceRandevu = serviceRandevu;
            _serviceServis = serviceServis;
        }
        [Authorize(Policy = "CustomerPolicy")]
        public async Task<IActionResult> Index()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var model = int.TryParse(id, out var kullaniciId) ? await _service.FindAsync(kullaniciId) : null;
            if (model is null)
            {
                // Eski oturumlarda kullanıcı numarası yoktur, yeniden giriş istenir.
                return RedirectToAction(nameof(Logout));
            }
            var randevular = await _serviceRandevu.GetAllAsync(r => r.KullaniciId == model.Id);
            var servisIdleri = randevular.Where(r => r.ServisId != null).Select(r => r.ServisId!.Value).ToList();
            if (servisIdleri.Count > 0)
            {
                var servisler = await _serviceServis.GetAllAsync(s => servisIdleri.Contains(s.Id));
                foreach (var randevu in randevular)
                {
                    randevu.Servis = servisler.FirstOrDefault(s => s.Id == randevu.ServisId);
                }
            }
            ViewBag.Randevular = randevular.OrderByDescending(r => r.Tarih).ToList();
            return View(model);
        }
        public IActionResult Register(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Kullanici kullanici, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            kullanici.Id = 0;
            if (kullanici.Sifre?.Length < 8)
            {
                ModelState.AddModelError(nameof(Kullanici.Sifre), "Şifre en az 8 karakter olmalı!");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    var rol = await _serviceRol.GetAsync(r=>r.Adi == "Customer");
                    if (rol == null)
                    {
                        ModelState.AddModelError("","Kayıt Başarısız!");
                        return View(kullanici);
                    }
                    if (await _service.GetAsync(k => k.Email == kullanici.Email) != null)
                    {
                        ModelState.AddModelError("","Bu e-posta ile kayıtlı bir üye var!");
                        return View(kullanici);
                    }
                    kullanici.RolId = rol.Id;
                    kullanici.AktifMi = true;
                    kullanici.Sifre = _hasher.HashPassword(kullanici, kullanici.Sifre);
                    await _service.AddAsync(kullanici);
                    await _service.SaveAsync();
                    TempData["Mesaj"] = "Kaydın tamam, şimdi giriş yapabilirsin.";
                    return RedirectToAction(nameof(Login), new { returnUrl });
                }
                catch (Exception)
                {
                    ModelState.AddModelError("","Hata Oluştu!");
                }
            }
            return View();
        }
        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(CustomerLoginViewModel customerViewModel, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                return View();
            }
            try
            {
                var account = await _service.GetAsync(k => k.Email == customerViewModel.Email && k.AktifMi);
                if (account == null || _hasher.VerifyHashedPassword(account, account.Sifre, customerViewModel.Sifre) == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError("", "Giriş Başarısız!");                    
                }
                else
                {
                    var rol = _serviceRol.Get(r => r.Id == account.RolId);
                    var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                        new Claim(ClaimTypes.Name, account.Adi),

                    };
                    if (rol is not null)
                    {
                        claims.Add(new Claim("Role",rol.Adi));
                    }
                    var userIdentity = new ClaimsIdentity(claims,"Login");
                    ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);
                    await HttpContext.SignInAsync(principal, OturumKontrolu.Ozellikler(customerViewModel.BeniHatirla));
                    // Yalnızca kendi sitemizdeki adrese döneriz, dışarıya yönlendirme yapılamaz.
                    if (Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    if (rol?.Adi == "Admin")
                    {
                       return Redirect("/Admin");
                    }
                    return Redirect("/Account");
                }
            }
            catch (Exception)
            {

                TempData["Mesaj"] = "Hata Oluştu";
            }
            return View();
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return Redirect("/");
        }
    }
}
