namespace HaliSahaApi.Models
{
    // Davet Gönderirken Kullanılacak Model
    public class DavetGonderDto
    {
        public int RezervasyonId { get; set; }
        public int GonderenId { get; set; }
        public string AliciEmail { get; set; } 
    }

    // Davet Cevaplarken Kullanılacak Model
    public class DavetCevapDto
    {
        public int DavetId { get; set; }
        public string Cevap { get; set; } 
    }

    // Listelerken Kullanılacak Model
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