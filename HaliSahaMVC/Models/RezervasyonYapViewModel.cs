using System;
using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    public class SaatDilimi
    {
        public TimeSpan Baslangic { get; set; }
        public bool DoluMu { get; set; }
    }

    public class RezervasyonYapViewModel
    {
        public Saha Saha { get; set; }
        public DateTime SecilenTarih { get; set; }
        public List<SaatDilimi> SaatDilimleri { get; set; }
        public string HataMesaji { get; set; }
    }
}