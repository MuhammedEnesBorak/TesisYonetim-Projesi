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

        [StringLength(1)] 
        public string Takim { get; set; } = "A";

        // İlişkiler
        [ForeignKey("RezervasyonId")]
        public virtual Rezervasyonlar Rezervasyon { get; set; }

        [ForeignKey("KullaniciId")]
        public virtual Kullanıcılar Kullanici { get; set; }
    }
}