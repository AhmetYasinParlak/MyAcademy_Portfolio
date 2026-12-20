using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class SocialMedia
    {
        public int SocialMediaId { get; set; }

        [Required(ErrorMessage = "Platform adı zorunludur.")]
        public string PlatformName { get; set; } = null!;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [Url(ErrorMessage = "Geçerli bir adres giriniz (https://...).")]
        public string Url { get; set; } = null!;

        [Required(ErrorMessage = "İkon seçiniz.")]
        public string IconClass { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}