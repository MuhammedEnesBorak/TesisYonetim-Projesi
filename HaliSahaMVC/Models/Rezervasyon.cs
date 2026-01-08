using System;
using System.ComponentModel.DataAnnotations;

namespace HaliSahaMVC.Models
{
    public class Rezervasyon
    {
        public int rez_id { get; set; }

        public int? kullanıcı_id { get; set; }

        public int saha_id { get; set; }
        public DateTime tarih { get; set; }
        public TimeSpan baslangic_saat { get; set; }
        public TimeSpan bitis_saat { get; set; }
        public string durum { get; set; }

        public string? misafir_adı { get; set; }
        public string? misafir_telefon { get; set; }

        // İlişkiler
        public Kullanıcı? Kullanıcı { get; set; }
        public Saha? Saha { get; set; }
    }
}