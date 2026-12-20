using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class Experience
    {
        public int ExperienceId { get; set; }

        [Required(ErrorMessage = "Pozisyon zorunludur.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Şirket adı zorunludur.")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Alt başlık zorunludur.")]
        public string SideTitle { get; set; }

        [Required(ErrorMessage = "Süre / tarih aralığı zorunludur.")]
        public string Duration { get; set; }

        [Required(ErrorMessage = "Çalışma türü zorunludur.")]
        public string WorkType { get; set; }

        public bool IsActive { get; set; } = true;
    }
}