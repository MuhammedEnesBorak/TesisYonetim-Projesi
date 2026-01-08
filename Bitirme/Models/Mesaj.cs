using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    [Table("Mesajlar")] // Veritabanındaki tablo adı
    public class Mesaj
    {
        [Key]
        [Column("mesaj_id")] // Veritabanındaki sütun adı
        public int Id { get; set; }

        [Column("gonderen_id")]
        public int GonderenId { get; set; }

        [Column("alici_id")]
        public int AliciId { get; set; }

        [Column("icerik")]
        public string Icerik { get; set; }

        [Column("tarih")]
        public DateTime? Tarih { get; set; } = DateTime.Now; // Görselde 'Allow Null' görünüyor, o yüzden nullable (?) yaptım

        // İlişkiler
        [ForeignKey("GonderenId")]
        public virtual Kullanıcılar Gonderen { get; set; }

        [ForeignKey("AliciId")]
        public virtual Kullanıcılar Alici { get; set; }
    }
}