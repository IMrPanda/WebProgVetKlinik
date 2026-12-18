using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using WebProgVetKlinik.Services;

namespace WebProgVetKlinik.Mcp
{
    [McpServerToolType]
    public class VetMcpTools
    {

        // klinikleri listeleme

        [McpServerTool, Description("Sistemdeki tüm veteriner kliniklerinin listesini getirir.")]
        public static async Task<string> KlinikleriListele(IClinicService clinicService)
        {
            var clinics = await clinicService.GetAllAsync();
            var result = clinics.Select(c => new
            {
                c.Id,
                c.Name,
                c.Adres,
                c.TelNo,
                Acilis = c.OpTime.ToString("HH:mm"),
                Kapanis = c.EndingTime.ToString("HH:mm")
            });

            return JsonSerializer.Serialize(result);
        }

        // hizmetleri listeleme

        [McpServerTool, Description("Hizmetleri listeler. İsteğe bağlı olarak clinicId verilerek belirli bir kliniğin hizmetleri filtrelenebilir.")]
        public static async Task<string> HizmetleriListele(
            IServiceService serviceService,
            [Description("Filtrelenecek klinik ID (opsiyonel)")] int? clinicId = null)
        {
            var services = await serviceService.GetAllAsync(clinicId);
            var result = services.Select(s => new
            {
                s.Id,
                s.Name,
                s.DurationMinutes,
                s.Price,
                Klinik = s.Clinic?.Name
            });

            return JsonSerializer.Serialize(result);
        }

        // veteriner çalışma saatlerini listeleme

        [McpServerTool, Description("Veteriner hekimleri ve çalışma (müsaitlik) saatlerini listeler.")]
        public static async Task<string> VeterinerleriListele(
            IVeterinerService vetService,
            [Description("Filtrelenecek klinik ID (opsiyonel)")] int? clinicId = null)
        {
            var vets = await vetService.GetAllAsync(clinicId);
            var result = vets.Select(v => new
            {
                v.Id,
                v.FullName,
                v.Specialization,
                Klinik = v.Clinic?.Name,
                Musaitlikler = v.Availabilities.Select(a => new
                {
                    Gun = a.DayOfWeek.ToString(),
                    Saat = $"{a.StartTime:HH:mm}-{a.EndTime:HH:mm}"
                })
            });

            return JsonSerializer.Serialize(result);
        }

        // randevuları listeleme

        [McpServerTool, Description("Sistemdeki randevuları listeler.")]
        public static async Task<string> RandevulariListele(IRandevuService randevuService)
        {
            var list = await randevuService.GetAllAsync();
            var result = list.Select(r => new
            {
                r.Id,
                Tarih = r.RandevuDate.ToString("yyyy-MM-dd"),
                Saat = $"{r.StartTime:HH:mm}-{r.EndTime:HH:mm}",
                Durum = r.Status.ToString(),
                Hayvan = r.Hayvan?.Name,
                Klinik = r.Clinic?.Name,
                Hizmet = r.Service?.Name,
                Veteriner = r.Veteriner?.FullName
            });

            return JsonSerializer.Serialize(result);
        }
    }
}
