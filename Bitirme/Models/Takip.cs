using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    public class Takip
    {
        [Key]
        public int Id { get; set; }

        public int TakipEdenId { get; set; }
        public int TakipEdilenId { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;

        // İlişkiler
        [ForeignKey("TakipEdenId")]
        public virtual Kullanıcılar TakipEden { get; set; }

        [ForeignKey("TakipEdilenId")]
        public virtual Kullanıcılar TakipEdilen { get; set; }
    }
}