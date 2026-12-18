using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProgVetKlinik.Models;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly IRandevuService _randevuService;
        private readonly IPetService _petService;
        private readonly IClinicService _clinicService;
        private readonly IServiceService _serviceService;
        private readonly IVeterinerService _vetService;

        public RandevuController(
            IRandevuService randevuService,
            IPetService petService,
            IClinicService clinicService,
            IServiceService serviceService,
            IVeterinerService vetService)
        {
            _randevuService = randevuService;
            _petService = petService;
            _clinicService = clinicService;
            _serviceService = serviceService;
            _vetService = vetService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: Randevu
        public async Task<IActionResult> Index()
        {
            List<Randevu> list;

            if (User.IsInRole("Admin"))
                list = await _randevuService.GetAllAsync();
            else if (User.IsInRole("Veteriner"))
                list = await _randevuService.GetByVetUserIdAsync(CurrentUserId);
            else
                list = await _randevuService.GetByUserIdAsync(CurrentUserId);

            return View(list);
        }


        // GET: Create
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();
            return View(new Randevu());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HayvanId,ClinicId,ServiceId,VeterinerId,RandevuDate,StartTime,Notlar")] Randevu randevu)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(randevu.ClinicId);
                return View(randevu);
            }

            var result = await _randevuService.CreateAsync(randevu, CurrentUserId);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage!);
                await LoadDropdownsAsync(randevu.ClinicId);
                return View(randevu);
            }

            TempData["Success"] = "Randevunuz başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        // POST: ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, RandevuDurum status)
        {
            var result = await _randevuService.UpdateStatusAsync(
                    id,
                    status,
                    CurrentUserId,
                    User.IsInRole("Admin"),
                    User.IsInRole("Veteriner"));


            if (!result.Success)
                TempData["Error"] = result.ErrorMessage;
            else
                TempData["Success"] = "Randevu durumu güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // klinik seçilince sadece o kliniğe ait özellikleri getirmek
        [HttpGet]
        public async Task<IActionResult> GetClinicOptions(int clinicId)
        {
            var services = await _serviceService.GetAllAsync(clinicId);
            var vets = await _vetService.GetAllAsync(clinicId);

            return Json(new
            {
                services = services.Select(s => new { id = s.Id, name = $"{s.Name} ({s.DurationMinutes} dk - {s.Price:N0} TL)" }),
                vets = vets.Select(v => new { id = v.Id, name = $"{v.FullName} ({v.Specialization})" })
            });
        }

        // Veteriner seçilince çalışma gün ve saatlerini getir
        [HttpGet]
        public async Task<IActionResult> GetVetAvailabilities(int vetId)
        {
            var vet = await _vetService.GetByIdAsync(vetId);
            if (vet == null)
                return Json(Array.Empty<object>());

            var gunler = new Dictionary<DayOfWeek, string>
    {
        { DayOfWeek.Monday, "Pazartesi" },
        { DayOfWeek.Tuesday, "Salı" },
        { DayOfWeek.Wednesday, "Çarşamba" },
        { DayOfWeek.Thursday, "Perşembe" },
        { DayOfWeek.Friday, "Cuma" },
        { DayOfWeek.Saturday, "Cumartesi" },
        { DayOfWeek.Sunday, "Pazar" }
    };

            var list = vet.Availabilities.Select(a => new
            {
                day = gunler[a.DayOfWeek],
                start = a.StartTime.ToString("HH:mm"),
                end = a.EndTime.ToString("HH:mm")
            });

            return Json(list);
        }


        private async Task LoadDropdownsAsync(int? selectedClinicId = null)
        {
            var pets = await _petService.GetByUserIdAsync(CurrentUserId);
            var clinics = await _clinicService.GetAllAsync();

            ViewBag.HayvanId = new SelectList(pets, "Id", "Name");
            ViewBag.ClinicId = new SelectList(clinics, "Id", "Name", selectedClinicId);

            if (selectedClinicId.HasValue)
            {
                var services = await _serviceService.GetAllAsync(selectedClinicId.Value);
                var vets = await _vetService.GetAllAsync(selectedClinicId.Value);
                ViewBag.ServiceId = new SelectList(services, "Id", "Name");
                ViewBag.VeterinerId = new SelectList(vets, "Id", "FullName");
            }
            else
            {
                ViewBag.ServiceId = new SelectList(Enumerable.Empty<SelectListItem>());
                ViewBag.VeterinerId = new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }
    }
}
