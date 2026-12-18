using Microsoft.EntityFrameworkCore;
using WebProgVetKlinik.Data;
using WebProgVetKlinik.Models;

namespace WebProgVetKlinik.Services
{
    public class RandevuService : IRandevuService
    {
        private readonly ApplicationDbContext _context;

        public RandevuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Randevu>> GetByUserIdAsync(string userId)
        {
            return await _context.Randevular
                .Include(r => r.Hayvan)
                .Include(r => r.Clinic)
                .Include(r => r.Service)
                .Include(r => r.Veteriner)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RandevuDate)
                .ThenByDescending(r => r.StartTime)
                .ToListAsync();
        }

        public async Task<List<Randevu>> GetAllAsync()
        {
            return await _context.Randevular
                .Include(r => r.User)
                .Include(r => r.Hayvan)
                .Include(r => r.Clinic)
                .Include(r => r.Service)
                .Include(r => r.Veteriner)
                .OrderByDescending(r => r.RandevuDate)
                .ThenByDescending(r => r.StartTime)
                .ToListAsync();
        }

        public async Task<List<Randevu>> GetByVetUserIdAsync(string vetUserId)
        {
            return await _context.Randevular
                .Include(r => r.User)
                .Include(r => r.Hayvan)
                .Include(r => r.Clinic)
                .Include(r => r.Service)
                .Include(r => r.Veteriner)
                .Where(r => r.Veteriner != null && r.Veteriner.UserId == vetUserId)
                .OrderByDescending(r => r.RandevuDate)
                .ThenByDescending(r => r.StartTime)
                .ToListAsync();
        }


        public async Task<ServiceCevap> CreateAsync(Randevu randevu, string userId)
        {
            // geçmiş tarih kontrolü
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (randevu.RandevuDate < today)
                return ServiceCevap.Fail("Geçmiş bir tarihe randevu alınamaz.");

            if (randevu.RandevuDate == today && randevu.StartTime <= TimeOnly.FromDateTime(DateTime.Now))
                return ServiceCevap.Fail("Bugün için geçmiş bir saate randevu alınamaz.");

            // hayvan kullanıcının mı kontrolü
            var petExists = await _context.Hayvanlar
                .AnyAsync(h => h.Id == randevu.HayvanId && h.UserId == userId);
            if (!petExists)
                return ServiceCevap.Fail("Seçilen evcil hayvan bulunamadı.");

            // hizmet seçilen klinikte var mı kontrolü
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == randevu.ServiceId && s.ClinicId == randevu.ClinicId);
            if (service == null)
                return ServiceCevap.Fail("Seçilen hizmet bu kliniğe ait değil.");

            // veteriner seçilen klinikte var mı kontrolü
            var vet = await _context.Veterinerler
                .Include(v => v.Availabilities)
                .FirstOrDefaultAsync(v => v.Id == randevu.VeterinerId && v.ClinicId == randevu.ClinicId);
            if (vet == null)
                return ServiceCevap.Fail("Seçilen veteriner bu klinikte çalışmıyor.");

            // bitiş saatini hizmet süresine göre otomatik hesapla
            var endTime = randevu.StartTime.AddMinutes(service.DurationMinutes);
            if (endTime <= randevu.StartTime)
                return ServiceCevap.Fail("Randevu saati gün sonunu aşamaz.");

            // veteriner o gün ve saat aralığında müsait mi?
            var dayOfWeek = randevu.RandevuDate.DayOfWeek;
            var isAvailable = vet.Availabilities.Any(a =>
                a.DayOfWeek == dayOfWeek &&
                randevu.StartTime >= a.StartTime &&
                endTime <= a.EndTime);

            if (!isAvailable)
                return ServiceCevap.Fail("Seçilen veteriner hekim bu gün ve saat aralığında çalışmıyor.");

            // aynı veterinerin o tarihte çakışan başka randevusu var mı?
            var hasConflict = await _context.Randevular.AnyAsync(r =>
                r.VeterinerId == randevu.VeterinerId &&
                r.RandevuDate == randevu.RandevuDate &&
                r.Status != RandevuDurum.Cancelled &&
                randevu.StartTime < r.EndTime &&
                endTime > r.StartTime);

            if (hasConflict)
                return ServiceCevap.Fail("Seçilen veteriner hekimin bu saat aralığında başka bir randevusu var.");

            randevu.UserId = userId;
            randevu.EndTime = endTime;
            randevu.Status = RandevuDurum.Pending;
            randevu.CreatedAt = DateTime.Now;

            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

        public async Task<ServiceCevap> UpdateStatusAsync(int id, RandevuDurum newStatus, string userId, bool isAdmin, bool isVet)
        {
            var randevu = await _context.Randevular
                .Include(r => r.Veteriner)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu == null)
                return ServiceCevap.Fail("Randevu bulunamadı.");

            if (isAdmin)
            {
                //  her randevuyu yönetebilir
            }
            else if (isVet)
            {
                if (randevu.Veteriner?.UserId != userId)
                    return ServiceCevap.Fail("Sadece size ait randevular üzerinde işlem yapabilirsiniz.");
            }
            else
            {
                if (randevu.UserId != userId)
                    return ServiceCevap.Fail("Bu randevu üzerinde işlem yapma yetkiniz yok.");

                if (newStatus != RandevuDurum.Cancelled)
                    return ServiceCevap.Fail("Sadece randevu iptal işlemi yapabilirsiniz.");
            }

            randevu.Status = newStatus;
            await _context.SaveChangesAsync();
            return ServiceCevap.Ok();
        }

    }
}
