using System.ComponentModel.DataAnnotations;

namespace WebProgVetKlinik.Models;

public class Clinic : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Klinik adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Klinik adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Klinik Adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres alanı zorunludur.")]
    [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
    [Display(Name = "Adres")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açılış saati zorunludur.")]
    [Display(Name = "Açılış Saati")]
    public TimeOnly OpeningTime { get; set; } = new TimeOnly(9, 0);

    [Required(ErrorMessage = "Kapanış saati zorunludur.")]
    [Display(Name = "Kapanış Saati")]
    public TimeOnly ClosingTime { get; set; } = new TimeOnly(18, 0);

    // İlişkiler
    public ICollection<Service> Services { get; set; } = new List<Service>();
    public ICollection<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ClosingTime <= OpeningTime)
        {
            yield return new ValidationResult(
                "Kapanış saati açılış saatinden sonra olmalıdır.",
                [nameof(ClosingTime)]);
        }
    }
}
