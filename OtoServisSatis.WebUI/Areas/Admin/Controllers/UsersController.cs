using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using System.Security.Claims;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class UsersController : Controller
    {
        private readonly IUserService _service;
        private readonly IService<Rol> _serviceRol;
        private readonly IPasswordHasher<Kullanici> _hasher;

        public UsersController(IUserService service, IService<Rol> serviceRol, IPasswordHasher<Kullanici> hasher)
        {
            _service = service;
            _serviceRol = serviceRol;
            _hasher = hasher;
        }

        // GET: UsersController
        public async Task<ActionResult> Index()
        {
            var model = await _service.GetCustomList();
            return View(model);
        }

        // GET: UsersController/Create
        public async Task<ActionResult> Create()
        {
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id","Adi");
            return View();
        }

        // POST: UsersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Kullanici kullanici)
        {
            if (await _service.GetAsync(k => k.Email == kullanici.Email) is not null)
            {
                ModelState.AddModelError(nameof(Kullanici.Email), "Bu e-posta ile kayıtlı bir kullanıcı var!");
            }
            if(ModelState.IsValid)
            {
                try
                {
                    kullanici.Sifre = _hasher.HashPassword(kullanici, kullanici.Sifre);
                    await _service.AddAsync(kullanici);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("","Kaydedilemedi, bilgileri kontrol edip yeniden dene.");
                }
            }
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi");
            return View(kullanici);

        }

        // GET: UsersController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi");
            return model is null ? NotFound() : View(model);
        }

        // POST: UsersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Kullanici kullanici)
        {
            // Şifre alanı boş bırakılırsa mevcut şifre korunur.
            ModelState.Remove(nameof(Kullanici.Sifre));
            var current = (await _service.GetCustomList(k => k.Id == id)).FirstOrDefault();
            if (current is null)
            {
                return NotFound();
            }
            kullanici.Id = id;
            if (KendiHesabi(id) && (!kullanici.AktifMi || kullanici.RolId != current.RolId))
            {
                ModelState.AddModelError("", "Kendi hesabını pasif yapamaz ya da rolünü değiştiremezsin.");
            }
            if ((await _service.GetCustomList(k => k.Email == kullanici.Email && k.Id != id)).Count > 0)
            {
                ModelState.AddModelError(nameof(Kullanici.Email), "Bu e-posta ile kayıtlı bir kullanıcı var!");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    kullanici.Sifre = string.IsNullOrEmpty(kullanici.Sifre)
                        ? current.Sifre
                        : _hasher.HashPassword(kullanici, kullanici.Sifre);
                    _service.Update(kullanici);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("","Kaydedilemedi, bilgileri kontrol edip yeniden dene.");
                }
            }
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi");
            return View(kullanici);
        }

        // GET: UsersController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var model = await _service.FindAsync(id);
            return model is null ? NotFound() : View(model);
        }

        // POST: UsersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Kullanici form)
        {
            var kayit = await _service.FindAsync(id);
            if (kayit is null)
            {
                return NotFound();
            }
            if (KendiHesabi(id))
            {
                TempData["Mesaj"] = "Kendi hesabını silemezsin.";
                return RedirectToAction(nameof(Index));
            }
            _service.Delete(kayit);
            await _service.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        // Yönetici kendini silemediği için panelde her zaman en az bir yönetici kalır.
        private bool KendiHesabi(int id) => User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString();
    }
}
