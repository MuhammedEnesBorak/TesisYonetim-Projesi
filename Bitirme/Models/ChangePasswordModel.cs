using System.ComponentModel.DataAnnotations;

namespace HaliSahaApi.Models
{
    public class ChangePasswordModel
    {
        [Required]
        public int KullaniciId { get; set; }

        [Required]
        public string EskiSifre { get; set; }

        [Required]
        public string YeniSifre { get; set; }
    }
}