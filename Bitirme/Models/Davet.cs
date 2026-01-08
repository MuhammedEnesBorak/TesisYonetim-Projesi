using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    public class Davet
    {
        [Key]
        public int Id { get; set; }

        public int RezervasyonId { get; set; } // Hangi maç için?
        public int GonderenId { get; set; }    // Kim çağırdı? (Maç Sahibi)
        public int AliciId { get; set; }       // Kime gitti?

        public string Durum { get; set; } = "Bekliyor"; // "Bekliyor", "Kabul", "Red"

        public DateTime GonderimTarihi { get; set; } = DateTime.Now;

        // İlişkiler
        [ForeignKey("RezervasyonId")]
        public virtual Rezervasyonlar Rezervasyon { get; set; }

        [ForeignKey("GonderenId")]
        public virtual Kullanıcılar Gonderen { get; set; }

        [ForeignKey("AliciId")]
        public virtual Kullanıcılar Alici { get; set; }
    }
}