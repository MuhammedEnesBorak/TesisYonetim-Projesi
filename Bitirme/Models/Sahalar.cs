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

        // Eğer veri gelmezse veritabanına otomatik olarak boş string ("") gönderir, NULL göndermez.
        public string? aciklama { get; set; } // Soru işareti (?) varsa OPSİYONEL demektir.

        // *** İLİŞKİLER ***

        // *** DÜZELTME: [JsonIgnore] BURADAN SİLİNDİ ***
        // Artık API, "Bu sahanın sahibi kim?" sorusunun cevabını (Ahmet, Mehmet vb.) gönderecek.
        public virtual Kullanıcılar? Kullanıcı { get; set; }

        [JsonIgnore] // Rezervasyon listesi hala gizli kalsın (Döngü olmasın diye)
        public virtual ICollection<Rezervasyonlar> Rezervasyonlar { get; set; } = new List<Rezervasyonlar>();
    }
}