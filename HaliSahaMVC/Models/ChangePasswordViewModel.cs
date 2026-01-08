using System.ComponentModel.DataAnnotations;

namespace HaliSahaMVC.Models
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Eski şifre alanı zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Eski Şifreniz")]
        public string EskiSifre { get; set; }

        [Required(ErrorMessage = "Yeni şifre alanı zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni Şifreniz")]
        public string YeniSifre { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Yeni Şifreniz (Tekrar)")]
        [Compare("YeniSifre", ErrorMessage = "Yeni şifreler uyuşmuyor.")]
        public string YeniSifreTekrar { get; set; }
    }
}