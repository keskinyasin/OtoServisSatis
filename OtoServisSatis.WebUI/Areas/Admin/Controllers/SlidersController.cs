using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Utils;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class SlidersController : Controller
    {
        private readonly IService<Slider> _service;
        public SlidersController(IService<Slider> service)
        {
            _service = service;
        }

        // GET: SlidersController
        public async Task<ActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }

        // GET: SlidersController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SlidersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Slider collection,IFormFile? Resim)
        {
            try
            {
                collection.Resim = await FileHelper.FileLoaderAsync(Resim, "/Img/Slider/");
                await _service.AddAsync(collection);
                await _service.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Kaydedilemedi. Resim eklediysen .jpg, .png, .webp ya da .gif olmalı.");
                return View(collection);
            }
        }

        // GET: SlidersController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var data = await _service.FindAsync(id);
            return data is null ? NotFound() : View(data);
        }

        // POST: SlidersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Slider collection,IFormFile? Resim)
        {
            try
            {
                if (Resim is not null)
                {
                    collection.Resim = await FileHelper.FileLoaderAsync(Resim, "/Img/Slider");
                }
                _service.Update(collection);
                await _service.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Kaydedilemedi. Resim eklediysen .jpg, .png, .webp ya da .gif olmalı.");
                return View(collection);
            }
        }

        // GET: SlidersController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var data = await _service.FindAsync(id);
            return data is null ? NotFound() : View(data);
        }

        // POST: SlidersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Slider form)
        {
            var kayit = await _service.FindAsync(id);
            if (kayit is null)
            {
                return NotFound();
            }
            _service.Delete(kayit);
            await _service.SaveAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
