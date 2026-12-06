using System.ComponentModel.DataAnnotations;

namespace WebProgVetKlinik.Models;

public class Pet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
    [Display(Name = "Hayvan Adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür alanı zorunludur.")]
    [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir.")]
    [Display(Name = "Tür")]
    public string Species { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Irk en fazla 100 karakter olabilir.")]
    [Display(Name = "Irk")]
    public string? Breed { get; set; }

    [Display(Name = "Doğum Tarihi")]
    public DateOnly? BirthDate { get; set; }

    [Range(0.1, 200, ErrorMessage = "Kilo 0.1 ile 200 kg arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public double? WeightKg { get; set; }

    // Evcil hayvanın sahibi (ApplicationUser.Id) - IDOR koruması için
    [Required]
    [StringLength(450)]
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }

    // İlişkiler
    public ICollection<VaccineRecord> VaccineRecords { get; set; } = new List<VaccineRecord>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
