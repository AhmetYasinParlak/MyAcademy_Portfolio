using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class Skill
    {
        public int SkillId { get; set; }

        [Required(ErrorMessage = "Yetenek adı zorunludur.")]
        public string Name { get; set; }

       

        public bool IsActive { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir grup seçiniz.")]
        public int SkillGroupId { get; set; }

        public SkillGroup? SkillGroup { get; set; }
    }
}