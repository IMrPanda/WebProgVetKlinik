using System.ComponentModel.DataAnnotations;

namespace WebProgVetKlinik.Models
{
    public class VeterinerMüsait
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Veteriner seçimi zorunludur.")]
        [Display(Name = "Veteriner Hekim")]
        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        [Required(ErrorMessage = "Gün seçimi zorunludur.")]
        [Display(Name = "Gün")]
        public DayOfWeek DayOfWeek { get; set; }

        [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
        [Display(Name = "Başlangıç Saati")]
        public TimeOnly StartTime { get; set; } = new TimeOnly(9, 0);

        [Required(ErrorMessage = "Bitiş saati zorunludur.")]
        [Display(Name = "Bitiş Saati")]
        public TimeOnly EndTime { get; set; } = new TimeOnly(17, 0);
    }
}
