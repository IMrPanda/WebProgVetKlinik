using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebProgVetKlinik.Models
{
    public class Hayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(60)]
        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur.")]
        [StringLength(40)]
        [Display(Name = "Tür (Kedi, Köpek vb.)")]
        public string Tür{ get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Irk")]
        public string? Irk { get; set; }

        [Range(0, 50, ErrorMessage = "Yaş 0 ile 50 arasında olmalıdır.")]
        [Display(Name = "Yaş")]
        public int Age { get; set; }

        // Hayvanın sahibi 
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }
    }
}
