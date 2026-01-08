using System;
using System.ComponentModel.DataAnnotations;

namespace HaliSahaApi.Models
{
    public class RezervasyonCreateModel
    {
       
        public int? kullanıcı_id { get; set; }

        [Required]
        public int saha_id { get; set; }

        [Required]
        public DateTime tarih { get; set; }

        [Required]
        public TimeSpan baslangic_saat { get; set; }

        [Required]
        public TimeSpan bitis_saat { get; set; }

        public string? misafir_adı { get; set; }
        public string? misafir_telefon { get; set; }
    }
}