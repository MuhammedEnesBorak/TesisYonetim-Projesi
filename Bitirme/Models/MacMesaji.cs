using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HaliSahaApi.Models
{
    public class MacMesaji
    {
        [Key]
        public int Id { get; set; }

        public int RezervasyonId { get; set; }

        public int GonderenId { get; set; }

        // DÜZELTME: Veritabanındaki ismin aynısı olmalı
        public string Mesaj { get; set; }

        public DateTime Tarih { get; set; }

        // İlişkiler
        [ForeignKey("RezervasyonId")]
        public virtual Rezervasyonlar Rezervasyon { get; set; }

        [ForeignKey("GonderenId")]
        public virtual Kullanıcılar Gonderen { get; set; }
    }
}