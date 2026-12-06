using System.ComponentModel.DataAnnotations;

namespace WebProgVetKlinik.Models;

public class Veterinarian
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Veteriner adı soyadı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [StringLength(150, ErrorMessage = "Uzmanlık alanı en fazla 150 karakter olabilir.")]
    [Display(Name = "Uzmanlık Alanı")]
    public string Specialty { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;

    [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
    [Display(Name = "Klinik")]
    public int ClinicId { get; set; }
    public Clinic? Clinic { get; set; }

    // ASP.NET Core Identity kullanıcısıyla (Veteriner rolü) eşleştirme için
    [StringLength(450)]
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    // İlişkiler
    public ICollection<Service> Services { get; set; } = new List<Service>();
    public ICollection<VetAvailability> Availabilities { get; set; } = new List<VetAvailability>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
