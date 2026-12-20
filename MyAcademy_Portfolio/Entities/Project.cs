using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Proje başlığı zorunludur.")]
        [MinLength(3, ErrorMessage = "Başlık en az 3 karakter olmalıdır.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [MinLength(10, ErrorMessage = "Açıklama en az 10 karakter olmalıdır.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "GitHub bağlantısı zorunludur.")]
        [Url(ErrorMessage = "Geçerli bir bağlantı giriniz (https://...).")]
        public string GithubUrl { get; set; }

        [Url(ErrorMessage = "Geçerli bir görsel bağlantısı giriniz (https://...).")]
        public string? CoverImageUrl { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçiniz.")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public bool IsActive { get; set; } = true;
    }
}