using System.ComponentModel.DataAnnotations;

namespace HaliSahaApi.Models
{
    public class RegisterApiModel
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        public string Sifre { get; set; }

        // *** GÜNCELLEME: '?' kaldırıldı ve [Required] eklendi ***
        [Required(ErrorMessage = "Telefon alanı zorunludur.")]
        public string Telefon { get; set; }
    }
}