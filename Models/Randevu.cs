using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebProgVetKlinik.Models
{
    public enum RandevuDurum
    {
        [Display(Name = "Bekliyor")]
        Pending = 0,

        [Display(Name = "Onaylandı")]
        Approved = 1,

        [Display(Name = "İptal Edildi")]
        Cancelled = 2,

        [Display(Name = "Tamamlandı")]
        Completed = 3
    }

    public class Randevu
    {
        public int Id { get; set; }

        // Randevuyu alan kullanıcı
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
        [Display(Name = "Evcil Hayvan")]
        public int HayvanId { get; set; }
        public Hayvan? Hayvan { get; set; }

        [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
        [Display(Name = "Klinik")]
        public int ClinicId { get; set; }
        public Clinic? Clinic { get; set; }

        [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
        [Display(Name = "Hizmet")]
        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
        [Display(Name = "Veteriner Hekim")]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
        [Display(Name = "Tarih")]
        public DateOnly RandevuDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
        [Display(Name = "Başlangıç Saati")]
        public TimeOnly StartTime { get; set; } = new TimeOnly(10, 0);

        [Display(Name = "Bitiş Saati")]
        public TimeOnly EndTime { get; set; }

        [Display(Name = "Durum")]
        public RandevuDurum Status { get; set; } = RandevuDurum.Pending;

        [StringLength(300)]
        [Display(Name = "Notlar")]
        public string? Notlar{ get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
