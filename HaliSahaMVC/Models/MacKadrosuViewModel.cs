using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    public class MacKadrosuViewModel
    {
        public int RezervasyonId { get; set; }
        public Rezervasyon RezervasyonBilgisi { get; set; }

        public List<KadroOyuncusu> Oyuncular { get; set; } = new List<KadroOyuncusu>();

        public List<BekleyenDavetViewModel> BekleyenDavetler { get; set; } = new List<BekleyenDavetViewModel>();

        public List<Kullanıcı> TumKullanicilar { get; set; } = new List<Kullanıcı>();

        public string EklenecekEmail { get; set; }
    }

    // Bekleyen davetler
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
        public string Takim { get; set; }
    }
}