using Microsoft.AspNetCore.Mvc;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Controllers
{
    [Route("api")]
    [ApiController]
    public class VetApiController : ControllerBase
    {
        private readonly IClinicService _clinicService;
        private readonly IServiceService _serviceService;
        private readonly IVeterinerService _vetService;
        private readonly IRandevuService _randevuService;

        public VetApiController(
            IClinicService clinicService,
            IServiceService serviceService,
            IVeterinerService vetService,
            IRandevuService randevuService)
        {
            _clinicService = clinicService;
            _serviceService = serviceService;
            _vetService = vetService;
            _randevuService = randevuService;
        }

        // GET: clinics
        [HttpGet("clinics")]
        public async Task<IActionResult> GetClinics()
        {
            var clinics = await _clinicService.GetAllAsync();
            var result = clinics.Select(c => new
            {
                c.Id,
                c.Name,
                c.Adres,
                c.TelNo,
                OpTime = c.OpTime.ToString("HH:mm"),
                EndingTime = c.EndingTime.ToString("HH:mm")
            });

            return Ok(result);
        }

        // GET: services  veya  services?clinicId=1
        [HttpGet("services")]
        public async Task<IActionResult> GetServices([FromQuery] int? clinicId)
        {
            var services = await _serviceService.GetAllAsync(clinicId);
            var result = services.Select(s => new
            {
                s.Id,
                s.Name,
                s.Description,
                s.DurationMinutes,
                s.Price,
                ClinicName = s.Clinic?.Name
            });

            return Ok(result);
        }

        // GET: veterinerler  veya  veterinerler?clinicId=1
        [HttpGet("veterinerler")]
        public async Task<IActionResult> GetVeterinarians([FromQuery] int? clinicId)
        {
            var vets = await _vetService.GetAllAsync(clinicId);
            var result = vets.Select(v => new
            {
                v.Id,
                v.FullName,
                v.Specialization,
                v.Phone,
                ClinicName = v.Clinic?.Name,
                Availabilities = v.Availabilities.Select(a => new
                {
                    Day = a.DayOfWeek.ToString(),
                    Start = a.StartTime.ToString("HH:mm"),
                    End = a.EndTime.ToString("HH:mm")
                })
            });

            return Ok(result);
        }

        // GET: randevular  veya  randevular?date=2026-12-21
        [HttpGet("randevular")]
        public async Task<IActionResult> GetAppointments([FromQuery] DateOnly? date, [FromQuery] int? veterinerId)
        {
            var list = await _randevuService.GetAllAsync();

            if (date.HasValue)
                list = list.Where(r => r.RandevuDate == date.Value).ToList();

            if (veterinerId.HasValue)
                list = list.Where(r => r.VeterinerId == veterinerId.Value).ToList();

            var result = list.Select(r => new
            {
                r.Id,
                Date = r.RandevuDate.ToString("yyyy-MM-dd"),
                StartTime = r.StartTime.ToString("HH:mm"),
                EndTime = r.EndTime.ToString("HH:mm"),
                Status = r.Status.ToString(),
                Pet = r.Hayvan?.Name,
                Clinic = r.Clinic?.Name,
                Service = r.Service?.Name,
                Veteriner = r.Veteriner?.FullName
            });

            return Ok(result);
        }
    }
}
