using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class HeroSection
    {
        public int HeroSectionId { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Rozet metni zorunludur.")]
        public string SubTitle { get; set; } = null!;

        [Required(ErrorMessage = "Kısa tanıtım zorunludur.")]
        public string Description { get; set; } = null!;

        public string ImageUrl { get; set; } = "";
    }
}