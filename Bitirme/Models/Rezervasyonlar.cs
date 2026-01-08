using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HaliSahaApi.Models
{
    public class Rezervasyonlar
    {
        [Key]
        public int rez_id { get; set; }

        [ForeignKey("Kullanıcı")]
        public int? kullanıcı_id { get; set; }

        [ForeignKey("Saha")]
        public int saha_id { get; set; }

        public DateTime tarih { get; set; }
        public TimeSpan baslangic_saat { get; set; }
        public TimeSpan bitis_saat { get; set; }
        public string durum { get; set; } = string.Empty;

        // Misafir alanları
        public string? misafir_adı { get; set; }
        public string? misafir_telefon { get; set; }

        // *** DÜZELTME: [JsonIgnore] BURADAN KALDIRILDI! ***
        // Artık API bu bilgileri gönderecek.
        public virtual Kullanıcılar? Kullanıcı { get; set; }

        // *** DÜZELTME: [JsonIgnore] BURADAN KALDIRILDI! ***
        // Artık saha adını görebileceğiz.
        public virtual Sahalar? Saha { get; set; }

        // Liste üzerinde JsonIgnore kalmalı (Döngüyü önlemek için)
        [JsonIgnore]
        public virtual ICollection<MacOyuncusu> MacOyunculari { get; set; } = new List<MacOyuncusu>();
    }
}