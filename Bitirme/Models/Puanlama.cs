using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    public class Puanlama
    {
        [Key]
        public int Id { get; set; }

        public int RezervasyonId { get; set; } 

        public int OyVerenId { get; set; } 

        public int OyAlanId { get; set; } 

        [Range(1, 10)]
        public int Puan { get; set; } 

        public string? Yorum { get; set; }

        // İlişkiler
        [ForeignKey("OyVerenId")]
        public virtual Kullanıcılar? OyVeren { get; set; }

        [ForeignKey("OyAlanId")]
        public virtual Kullanıcılar? OyAlan { get; set; }
    }
}