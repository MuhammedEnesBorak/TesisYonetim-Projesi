using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    [Table("Mesajlar")] 
    public class Mesaj
    {
        [Key]
        [Column("mesaj_id")] 
        public int Id { get; set; }

        [Column("gonderen_id")]
        public int GonderenId { get; set; }

        [Column("alici_id")]
        public int AliciId { get; set; }

        [Column("icerik")]
        public string Icerik { get; set; }

        [Column("tarih")]
        public DateTime? Tarih { get; set; } = DateTime.Now; 

        // İlişkiler
        [ForeignKey("GonderenId")]
        public virtual Kullanıcılar Gonderen { get; set; }

        [ForeignKey("AliciId")]
        public virtual Kullanıcılar Alici { get; set; }
    }
}