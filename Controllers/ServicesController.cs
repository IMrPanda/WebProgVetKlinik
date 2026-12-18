using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProgVetKlinik.Models;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServicesController : Controller
    {
        private readonly IServiceService _serviceService;
        private readonly IClinicService _clinicService;

        public ServicesController(IServiceService serviceService, IClinicService clinicService)
        {
            _serviceService = serviceService;
            _clinicService = clinicService;
        }

        // GET: Services 
        public async Task<IActionResult> Index(int? clinicId)
        {
            var services = await _serviceService.GetAllAsync(clinicId);
            await LoadClinicsDropdownAsync(clinicId);
            ViewBag.SelectedClinicId = clinicId;

            return View(services);
        }

        // ----------------------------------------------

        // GET: Create
        public async Task<IActionResult> Create()
        {
            await LoadClinicsDropdownAsync();
            return View(new Service());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,DurationMinutes,Price,ClinicId")] Service service)
        {
            if (!ModelState.IsValid)
            {
                await LoadClinicsDropdownAsync(service.ClinicId);
                return View(service);
            }

            var result = await _serviceService.CreateAsync(service);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                await LoadClinicsDropdownAsync(service.ClinicId);
                return View(service);
            }

            TempData["Success"] = "Hizmet başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _serviceService.GetByIdAsync(id);
            if (service == null)
                return NotFound();

            await LoadClinicsDropdownAsync(service.ClinicId);
            return View(service);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,DurationMinutes,Price,ClinicId")] Service service)
        {
            if (id != service.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadClinicsDropdownAsync(service.ClinicId);
                return View(service);
            }

            var result = await _serviceService.UpdateAsync(service);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                await LoadClinicsDropdownAsync(service.ClinicId);
                return View(service);
            }

            TempData["Success"] = "Hizmet başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------

        // GET: Delete , onay sayfası
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _serviceService.GetByIdAsync(id);
            if (service == null)
                return NotFound();

            return View(service);
        }

        // POST: Delete , silme işlemi
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _serviceService.DeleteAsync(id);
            if (!result.Success)
                TempData["Error"] = result.ErrorMessage;
            else
                TempData["Success"] = "Hizmet başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        // ViewBag.ClinicId liste
        private async Task LoadClinicsDropdownAsync(int? selectedClinicId = null)
        {
            var clinics = await _clinicService.GetAllAsync();
            ViewBag.ClinicId = new SelectList(clinics, "Id", "Name", selectedClinicId);
        }
    }
}
