using System.ComponentModel.DataAnnotations;

namespace HaliSahaMVC.Models
{
    public class Saha
    {
        public int saha_id { get; set; }
        public int kullanıcı_id { get; set; }
        public string saha_adi { get; set; }
        public string konum { get; set; }
        public string adres { get; set; }
        public decimal fiyat { get; set; }
        public int kapasite { get; set; }
        public string? aciklama { get; set; }

        // *** DÜZELTME BURADA: Soru işareti (?) EKLENDİ ***
        // Bu alanın form gönderilirken boş (null) olmasına izin vermeliyiz.
        public Kullanıcı? Kullanıcı { get; set; }
    }
}