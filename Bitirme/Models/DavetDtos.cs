namespace HaliSahaApi.Models
{
    // Davet Gönderirken Kullanılacak Model
    public class DavetGonderDto
    {
        public int RezervasyonId { get; set; }
        public int GonderenId { get; set; }
        public string AliciEmail { get; set; } // ID yerine E-posta ile davet atıyoruz
    }

    // Davet Cevaplarken (Kabul/Red) Kullanılacak Model
    public class DavetCevapDto
    {
        public int DavetId { get; set; }
        public string Cevap { get; set; } // "Kabul" veya "Red"
    }

    // Listelerken Kullanılacak Model (Ekran Çıktısı)
    public class DavetListesiDto
    {
        public int DavetId { get; set; }
        public string GonderenAdSoyad { get; set; }
        public string SahaAdi { get; set; }
        public string Tarih { get; set; }
        public string Saat { get; set; }
        public string Durum { get; set; }
    }
}