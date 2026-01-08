using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    public class MacOyuncusu
    {
        [Key]
        public int Id { get; set; }

        public int RezervasyonId { get; set; }
        public int KullaniciId { get; set; }

        // *** YENİ EKLENEN ALAN ***
        [StringLength(1)] // Sadece "A" veya "B"
        public string Takim { get; set; } = "A"; // Varsayılan A olsun

        // İlişkiler
        [ForeignKey("RezervasyonId")]
        public virtual Rezervasyonlar Rezervasyon { get; set; }

        [ForeignKey("KullaniciId")]
        public virtual Kullanıcılar Kullanici { get; set; }
    }
}