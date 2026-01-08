using System.ComponentModel.DataAnnotations;

namespace HaliSahaApi.Models
{
    public class LoginModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Sifre { get; set; }
    }
}