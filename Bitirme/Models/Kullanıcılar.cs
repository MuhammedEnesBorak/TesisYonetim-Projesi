using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HaliSahaApi.Models
{
    public class Kullanıcılar
    {
        [Key]
        public int kullanıcı_id { get; set; }

        public string? ad_soyad { get; set; }
        public string? email { get; set; }
        public string? sifre { get; set; }
        public string? telefon { get; set; }
        public string? rol { get; set; }

        // Oyuncu Bilgileri
        public string? mevki { get; set; }
        public string? yan_mevki { get; set; }
        public int? yetenek_puani { get; set; }

        // İstatistikler (HATA VEREN KISIM BURASIYDI - EKLENDİ)
        public double? OrtalamaPuan { get; set; }
        public int? OySayisi { get; set; }

        // Profil Resmi
        public string? profil_resmi { get; set; }

        // İlişkiler
        [JsonIgnore]
        public virtual ICollection<Sahalar>? Sahalar { get; set; }
        [JsonIgnore]
        public virtual ICollection<Rezervasyonlar>? Rezervasyonlar { get; set; }
    }
}