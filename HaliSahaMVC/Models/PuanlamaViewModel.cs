using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    public class PuanlamaViewModel
    {
        public int RezervasyonId { get; set; }

        public List<PuanlanacakOyuncu> Oyuncular { get; set; } = new List<PuanlanacakOyuncu>();

        public List<PuanVerItem> VerilenPuanlar { get; set; } = new List<PuanVerItem>();
    }

    public class PuanlanacakOyuncu
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; }
        public string Mevki { get; set; }

        public int? MevcutPuan { get; set; }
    }

    public class PuanVerItem
    {
        public int OyAlanId { get; set; }
        public int Puan { get; set; }
    }

    public class EskiPuanDto
    {
        public int OyAlanId { get; set; }
        public int Puan { get; set; }
    }
}