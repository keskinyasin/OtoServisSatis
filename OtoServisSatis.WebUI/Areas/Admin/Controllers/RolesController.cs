using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class RolesController : Controller
    {
        private static readonly string[] SistemRolleri = { "Admin", "User", "Customer" };
        private readonly IService<Kullanici> _serviceKullanici;
        private readonly IService<Rol> _service;

        public RolesController(IService<Rol> service, IService<Kullanici> serviceKullanici)
        {
            _serviceKullanici = serviceKullanici;
            _service = service;
        }

        // GET: RolesController
        public async Task<ActionResult> Index()
        {
            var model = await _service.GetAllAsync();
            return View(model);
        }

        // GET: RolesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RolesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Rol rol)
        {
            try
            {
                _service.Add(rol);
                _service.Save();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Kaydedilemedi, bilgileri kontrol edip yeniden dene.");
                return View(rol);
            }
        }

        // GET: RolesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            return model is null ? NotFound() : View(model);
        }

        // POST: RolesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Rol rol)
        {
            var kayit = await _service.FindAsync(id);
            if (kayit is null)
            {
                return NotFound();
            }
            if (SistemRolleri.Contains(kayit.Adi))
            {
                TempData["Mesaj"] = "Admin, User ve Customer rollerinin adı değiştirilemez, giriş sistemi bunları kullanıyor.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid)
            {
                return View(rol);
            }
            kayit.Adi = rol.Adi;
            await _service.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: RolesController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var model = await _service.FindAsync(id);
            return model is null ? NotFound() : View(model);
        }

        // POST: RolesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Rol form)
        {
            var kayit = await _service.FindAsync(id);
            if (kayit is null)
            {
                return NotFound();
            }
            if (SistemRolleri.Contains(kayit.Adi))
            {
                TempData["Mesaj"] = "Admin, User ve Customer rolleri silinemez, giriş sistemi bunları kullanıyor.";
                return RedirectToAction(nameof(Index));
            }
            if (await _serviceKullanici.GetAsync(k => k.RolId == id) is not null)
            {
                TempData["Mesaj"] = "Bu rolde kullanıcılar var. Önce onlara başka bir rol ver.";
                return RedirectToAction(nameof(Index));
            }
            _service.Delete(kayit);
            await _service.SaveAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
