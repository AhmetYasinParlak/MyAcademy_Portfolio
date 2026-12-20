using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class About
    {
        public int AboutId { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        public string NameSurname { get; set; } = null!;

        [Required(ErrorMessage = "Unvan zorunludur.")]
        public string JobTitle { get; set; } = null!;

        [Required(ErrorMessage = "Konum zorunludur.")]
        public string Location { get; set; } = null!;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        public string Expert { get; set; } = null!;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; } = null!;

        public string? OpenToWork { get; set; }
    }
}