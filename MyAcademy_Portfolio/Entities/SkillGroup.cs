using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class SkillGroup
    {
        public int SkillGroupId { get; set; }

        [Required(ErrorMessage = "Grup başlığı zorunludur.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Simge seçimi zorunludur.")]
        public string IconClass { get; set; }

        [Required(ErrorMessage = "Renk seçimi zorunludur.")]
        public string ColorClass { get; set; }

        public bool IsActive { get; set; } = true;

        public List<Skill> Skills { get; set; } = new();
    }
}