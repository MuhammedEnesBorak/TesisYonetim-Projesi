namespace HaliSahaApi.Models
{
    // Özel Mesaj Gönderme
    public class OzelMesajGonderDto
    {
        public int GonderenId { get; set; }
        public int AliciId { get; set; }
        public string Icerik { get; set; }
    }

    // Özel Mesaj Listeleme
    public class OzelMesajListeDto
    {
        public int Id { get; set; }
        public string GonderenAd { get; set; }
        public string Icerik { get; set; }
        public string TarihSaat { get; set; }
        public bool BenimMesajimMi { get; set; }
    }

    // Sohbet Kişileri Listesi
    public class SohbetKisiDto
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; }
        public string Rol { get; set; }

        public string? ProfilResmi { get; set; }
    }
}