using System.ComponentModel.DataAnnotations;

namespace WebProgVetKlinik.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    [Display(Name = "Evcil Hayvan")]
    public int PetId { get; set; }
    public Pet? Pet { get; set; }

    [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
    [Display(Name = "Veteriner Hekim")]
    public int VeterinarianId { get; set; }
    public Veterinarian? Veterinarian { get; set; }

    [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
    [Display(Name = "Hizmet")]
    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    [Required(ErrorMessage = "Başlangıç zamanı zorunludur.")]
    [Display(Name = "Başlangıç Zamanı")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Bitiş zamanı zorunludur.")]
    [Display(Name = "Bitiş Zamanı")]
    public DateTime EndTime { get; set; }

    [Display(Name = "Durum")]
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Bekliyor;

    [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    [Display(Name = "Sahip Notu / Şikayet")]
    public string? OwnerNotes { get; set; }

    [StringLength(1000, ErrorMessage = "Muayene notu en fazla 1000 karakter olabilir.")]
    [Display(Name = "Muayene Notu")]
    public string? ExaminationNotes { get; set; }

    [Display(Name = "Oluşturulma Tarihi")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
