using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HaliSahaApi.Models
{
    public class Sahalar
    {
        [Key]
        public int saha_id { get; set; }

        [ForeignKey("Kullanıcı")]
        public int kullanıcı_id { get; set; }

        public string saha_adi { get; set; } = string.Empty;

        public string? konum { get; set; }

        public string adres { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal fiyat { get; set; }

        public int kapasite { get; set; }

        public string? aciklama { get; set; } 

        // İLİŞKİLER
        public virtual Kullanıcılar? Kullanıcı { get; set; }

        [JsonIgnore]
        public virtual ICollection<Rezervasyonlar> Rezervasyonlar { get; set; } = new List<Rezervasyonlar>();
    }
}