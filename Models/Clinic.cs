using System.ComponentModel.DataAnnotations;
namespace WebProgVetKlinik.Models
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı girilmesi zorunludur.")]
        [StringLength(150, ErrorMessage = "Klinik adı en fazla 150 karakter olabilir.")]
        [Display(Name = "Klinik Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(200, ErrorMessage = "Adres en fazla 200 karakter olabilir.")]
        [Display(Name = "Adres")]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string TelNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açılış saati zorunludur.")]
        [Display(Name = "Açılış Saati")]
        public TimeOnly OpTime { get; set; } = new TimeOnly(9, 0);

        [Required(ErrorMessage = "Kapanış saati zorunludur.")]
        [Display(Name = "Kapanış Saati")]
        public TimeOnly EndingTime { get; set; } = new TimeOnly(18, 0);

        // kliniğin birden fazla Hizmeti olabilir
        public ICollection<Service> Services { get; set; } = new List<Service>();
        // kliniğin birden fazla Veterineri olabilir
        public ICollection<Veteriner> Veteriners { get; set; } = new List<Veteriner>();
    }
}

