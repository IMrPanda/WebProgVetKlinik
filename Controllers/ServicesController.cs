using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProgVetKlinik.Models;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class ServicesController : Controller
{
    private readonly IServiceCatalogService _serviceCatalogService;
    private readonly IClinicService _clinicService;

    public ServicesController(
        IServiceCatalogService serviceCatalogService,
        IClinicService clinicService)
    {
        _serviceCatalogService = serviceCatalogService;
        _clinicService = clinicService;
    }

    public async Task<IActionResult> Index(int? clinicId)
    {
        await PopulateClinicsDropdownAsync(clinicId);
        ViewBag.SelectedClinicId = clinicId;

        var services = await _serviceCatalogService.GetAllAsync(clinicId);
        return View(services);
    }

    public async Task<IActionResult> Details(int id)
    {
        var service = await _serviceCatalogService.GetByIdAsync(id);
        if (service is null)
        {
            return NotFound();
        }

        return View(service);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateClinicsDropdownAsync();
        return View(new Service());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,DurationMinutes,Price,ClinicId")] Service service)
    {
        if (!ModelState.IsValid)
        {
            await PopulateClinicsDropdownAsync(service.ClinicId);
            return View(service);
        }

        var result = await _serviceCatalogService.CreateAsync(service);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await PopulateClinicsDropdownAsync(service.ClinicId);
            return View(service);
        }

        TempData["Success"] = "Hizmet başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _serviceCatalogService.GetByIdAsync(id);
        if (service is null)
        {
            return NotFound();
        }

        await PopulateClinicsDropdownAsync(service.ClinicId);
        return View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,DurationMinutes,Price,ClinicId")] Service service)
    {
        if (id != service.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateClinicsDropdownAsync(service.ClinicId);
            return View(service);
        }

        var result = await _serviceCatalogService.UpdateAsync(service);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await PopulateClinicsDropdownAsync(service.ClinicId);
            return View(service);
        }

        TempData["Success"] = "Hizmet bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _serviceCatalogService.GetByIdAsync(id);
        if (service is null)
        {
            return NotFound();
        }

        return View(service);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _serviceCatalogService.DeleteAsync(id);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Hizmet silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateClinicsDropdownAsync(int? selectedClinicId = null)
    {
        var clinics = await _clinicService.GetAllAsync();
        ViewBag.HasClinics = clinics.Any();
        ViewBag.Clinics = new SelectList(clinics, nameof(Clinic.Id), nameof(Clinic.Name), selectedClinicId);
    }
}
