using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProgVetKlinik.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı girilmesi zorunludur.")]
        [StringLength(80, ErrorMessage = "Hizmet adı en fazla 80 karakter olabilir.")]
        [Display(Name = "Hizmet Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Süre zorunludur.")]
        [Range(5, 180, ErrorMessage = "Süre 5 ile 180 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int DurationMinutes { get; set; } = 30;

        [Required(ErrorMessage = "Ücret zorunludur.")]
        [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100.000 TL arasında olmalıdır.")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Ücret (TL)")]
        public decimal Price { get; set; }

        // Bu hizmet hangi kliniğe ait
        [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
        [Display(Name = "Klinik")]
        public int ClinicId { get; set; }
        public Clinic? Clinic { get; set; }
    }
}
