using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    public class Puanlama
    {
        [Key]
        public int Id { get; set; }

        public int RezervasyonId { get; set; } // Hangi maç?

        public int OyVerenId { get; set; } // Kim verdi?

        public int OyAlanId { get; set; } // Kime verdi?

        [Range(1, 10)]
        public int Puan { get; set; } // 1-10 arası

        public string? Yorum { get; set; }

        // İlişkiler
        [ForeignKey("OyVerenId")]
        public virtual Kullanıcılar? OyVeren { get; set; }

        [ForeignKey("OyAlanId")]
        public virtual Kullanıcılar? OyAlan { get; set; }
    }
}