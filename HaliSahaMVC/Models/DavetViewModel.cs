using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    public class DavetListesiViewModel
    {
        public int DavetId { get; set; }
        public string GonderenAdSoyad { get; set; }
        public string SahaAdi { get; set; }
        public string Tarih { get; set; }
        public string Saat { get; set; }
        public string Durum { get; set; } // "Bekliyor", "Kabul", "Red"
    }

    public class DavetCevapViewModel
    {
        public int DavetId { get; set; }
        public string Cevap { get; set; }
    }
}