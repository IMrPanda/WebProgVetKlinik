using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProgVetKlinik.Models;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinerController : Controller
    {
        private readonly IVeterinerService _vetService;
        private readonly IClinicService _clinicService;

        public VeterinerController(IVeterinerService vetService, IClinicService clinicService)
        {
            _vetService = vetService;
            _clinicService = clinicService;
        }

        // GET: Veteriner
        public async Task<IActionResult> Index(int? clinicId)
        {
            var vets = await _vetService.GetAllAsync(clinicId);
            await LoadClinicsDropdownAsync(clinicId);
            return View(vets);
        }

        // GET: Create
        public async Task<IActionResult> Create()
        {
            await LoadClinicsDropdownAsync();
            return View(new Veteriner());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Specialization,Phone,ClinicId")] Veteriner vet)
        {
            if (!ModelState.IsValid)
            {
                await LoadClinicsDropdownAsync(vet.ClinicId);
                return View(vet);
            }

            var result = await _vetService.CreateAsync(vet);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                await LoadClinicsDropdownAsync(vet.ClinicId);
                return View(vet);
            }

            TempData["Success"] = "Veteriner hekim başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var vet = await _vetService.GetByIdAsync(id);
            if (vet == null)
                return NotFound();

            await LoadClinicsDropdownAsync(vet.ClinicId);
            return View(vet);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Specialization,Phone,ClinicId")] Veteriner vet)
        {
            if (id != vet.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadClinicsDropdownAsync(vet.ClinicId);
                return View(vet);
            }

            var result = await _vetService.UpdateAsync(vet);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                await LoadClinicsDropdownAsync(vet.ClinicId);
                return View(vet);
            }

            TempData["Success"] = "Veteriner hekim başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            var vet = await _vetService.GetByIdAsync(id);
            if (vet == null)
                return NotFound();

            return View(vet);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _vetService.DeleteAsync(id);
            if (!result.Success)
                TempData["Error"] = result.ErrorMessage;
            else
                TempData["Success"] = "Veteriner hekim başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        // ---------------- MÜSAİTLİK ----------------

        // GET: Availabilities
        public async Task<IActionResult> Availabilities(int id)
        {
            var vet = await _vetService.GetByIdAsync(id);
            if (vet == null)
                return NotFound();

            return View(vet);
        }

        // POST: AddAvailability
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAvailability([Bind("VeterinerId,DayOfWeek,StartTime,EndTime")] VeterinerMüsait availability)
        {
            var result = await _vetService.AddAvailabilityAsync(availability);
            if (!result.Success)
                TempData["Error"] = result.ErrorMessage;
            else
                TempData["Success"] = "Müsaitlik saati eklendi.";

            return RedirectToAction(nameof(Availabilities), new { id = availability.VeterinerId });
        }

        // POST: DeleteAvailability
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAvailability(int availabilityId, int veterinarianId)
        {
            var result = await _vetService.DeleteAvailabilityAsync(availabilityId);
            if (!result.Success)
                TempData["Error"] = result.ErrorMessage;
            else
                TempData["Success"] = "Müsaitlik saati silindi.";

            return RedirectToAction(nameof(Availabilities), new { id = veterinarianId });
        }

        private async Task LoadClinicsDropdownAsync(int? selectedClinicId = null)
        {
            var clinics = await _clinicService.GetAllAsync();
            ViewBag.ClinicId = new SelectList(clinics, "Id", "Name", selectedClinicId);
        }
    }
}
