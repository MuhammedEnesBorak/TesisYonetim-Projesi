using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    public class MacKadrosuViewModel
    {
        public int RezervasyonId { get; set; }
        public Rezervasyon RezervasyonBilgisi { get; set; }

        // Kadro (Takım A, B ve H dahildir)
        public List<KadroOyuncusu> Oyuncular { get; set; } = new List<KadroOyuncusu>();

        // *** YENİ: Bekleyen Davetler ***
        public List<BekleyenDavetViewModel> BekleyenDavetler { get; set; } = new List<BekleyenDavetViewModel>();

        // Dropdown
        public List<Kullanıcı> TumKullanicilar { get; set; } = new List<Kullanıcı>();

        public string EklenecekEmail { get; set; }
    }

    // Bekleyen davetleri göstermek için
    public class BekleyenDavetViewModel
    {
        public int DavetId { get; set; }
        public string AliciAdSoyad { get; set; }
        public string AliciEmail { get; set; }
        public string GonderimTarihi { get; set; }
    }

    public class KadroOyuncusu
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; }
        public string Mevki { get; set; }
        public string Email { get; set; }
        public int? YetenekPuani { get; set; }
        public string Takim { get; set; } // "A", "B", "H"
    }
}