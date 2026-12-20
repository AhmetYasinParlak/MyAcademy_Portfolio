using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class Setting
    {
        public int SettingId { get; set; }

        [Required(ErrorMessage = "Site sahibi adı zorunludur.")]
        public string SiteOwnerName { get; set; } = null!;

        public string? CvUrl { get; set; }
    }
}