namespace HaliSahaApi.Models
{
    // Özel Mesaj Gönderme Paketi
    public class OzelMesajGonderDto
    {
        public int GonderenId { get; set; }
        public int AliciId { get; set; }
        public string Icerik { get; set; }
    }

    // Özel Mesaj Listeleme Paketi
    public class OzelMesajListeDto
    {
        public int Id { get; set; }
        public string GonderenAd { get; set; }
        public string Icerik { get; set; }
        public string TarihSaat { get; set; }
        public bool BenimMesajimMi { get; set; }
    }

    // Sohbet Kişileri Listesi Paketi (Fotoğraf Eklendi)
    public class SohbetKisiDto
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; }
        public string Rol { get; set; }

        // BU SATIR EKLENDİ:
        public string? ProfilResmi { get; set; }
    }
}