using System.ComponentModel.DataAnnotations;

namespace MyAcademy_Portfolio.Entities
{
    public class Message
    {
        public int MessageId { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        public string NameSurname { get; set; } = null!;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Konu zorunludur.")]
        public string Subject { get; set; } = null!;

        [Required(ErrorMessage = "Mesaj zorunludur.")]
        public string MessageDetail { get; set; } = null!;

        public DateTime SendDate { get; set; }
        public bool IsRead { get; set; }
    }
}