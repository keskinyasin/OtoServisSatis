using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Utils;
using System.Security.Claims;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoginController : Controller
    {
        private readonly IService<Kullanici> _service;
        private readonly IService<Rol> _serviceRole;
        private readonly IPasswordHasher<Kullanici> _hasher;

        public LoginController(IService<Kullanici> service, IService<Rol> serviceRole, IPasswordHasher<Kullanici> hasher)
        {
            _service = service;
            _serviceRole = serviceRole;
            _hasher = hasher;
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return Redirect("/Admin/Login");
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string email,string password)
        {
            try
            {
                var account = _service.Get(k=>k.Email == email && k.AktifMi);
                if (account == null || _hasher.VerifyHashedPassword(account, account.Sifre, password ?? "") == PasswordVerificationResult.Failed)
                {
                    TempData["Mesaj"] = "Giriş Başarısız";
                }
                else
                {
                    var rol = _serviceRole.Get(r=>r.Id == account.RolId);
                    var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                        new Claim(ClaimTypes.Name, account.Adi),
                        
                    };
                    if (rol is not null)
                    {
                        claims.Add(new Claim("Role", rol.Adi));
                    }
                    var userIdentity = new ClaimsIdentity(claims, "Login");
                    ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);
                    await HttpContext.SignInAsync(principal, OturumKontrolu.Ozellikler(beniHatirla: false));
                    return Redirect("/Admin");
                }
            }
            catch (Exception)
            {

                TempData["Mesaj"] = "Hata Oluştu";
            }
            return View();
        }
    }
}
