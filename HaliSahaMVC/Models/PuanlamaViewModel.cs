using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    public class PuanlamaViewModel
    {
        public int RezervasyonId { get; set; }

        // Ekrana basılacak oyuncu listesi (Özel model kullanıyoruz)
        public List<PuanlanacakOyuncu> Oyuncular { get; set; } = new List<PuanlanacakOyuncu>();

        // Formdan dönecek veriler
        public List<PuanVerItem> VerilenPuanlar { get; set; } = new List<PuanVerItem>();
    }

    // Listede gösterilecek oyuncu detayları
    public class PuanlanacakOyuncu
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; }
        public string Mevki { get; set; }

        // *** YENİ: Daha önce puan verilmişse burası dolu olacak ***
        public int? MevcutPuan { get; set; }
    }

    public class PuanVerItem
    {
        public int OyAlanId { get; set; }
        public int Puan { get; set; }
    }

    // API'den gelen veriyi karşılamak için yardımcı sınıf
    public class EskiPuanDto
    {
        public int OyAlanId { get; set; }
        public int Puan { get; set; }
    }
}