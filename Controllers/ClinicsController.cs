using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProgVetKlinik.Models;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClinicsController : Controller
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        // GET: /Clinics
        public async Task<IActionResult> Index()
        {
            var clinics = await _clinicService.GetAllAsync();
            return View(clinics);
        }

        //-------------------------------------

        // GET: Create
        public IActionResult Create()
        {
            return View(new Clinic());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Adres,TelNo,OpTime,EndingTime")] Clinic clinic)
        {
            if (!ModelState.IsValid)
                return View(clinic);

            var result = await _clinicService.CreateAsync(clinic);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                return View(clinic);
            }

            TempData["Success"] = "Klinik başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // -------------------------------------

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var clinic = await _clinicService.GetByIdAsync(id);
            if (clinic == null)
                return NotFound();

            return View(clinic);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Adres,TelNo,OpTime,EndingTime")] Clinic clinic)
        {
            if (id != clinic.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(clinic);

            var result = await _clinicService.UpdateAsync(clinic);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                return View(clinic);
            }

            TempData["Success"] = "Klinik başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // -------------------------------------

        // GET: Delete , onay sayfası
        public async Task<IActionResult> Delete(int id)
        {
            var clinic = await _clinicService.GetByIdAsync(id);
            if (clinic == null)
                return NotFound();

            return View(clinic);
        }

        // POST: Delete , silme işlemi
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _clinicService.DeleteAsync(id);
            if (!result.Success)
                TempData["Error"] = result.ErrorMessage;
            else
                TempData["Success"] = "Klinik başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
