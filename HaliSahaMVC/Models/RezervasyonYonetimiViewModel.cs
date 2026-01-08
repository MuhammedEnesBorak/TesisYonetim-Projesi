using Microsoft.AspNetCore.Mvc.Rendering;
using System; // DateTime? için eklendi
using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    public class RezervasyonYonetimiViewModel
    {
        public List<Rezervasyon> Rezervasyonlar { get; set; }
        public List<SelectListItem> SahaListesi { get; set; }

        public string SeciliDurum { get; set; }
        public int? SeciliSahaId { get; set; }

        public DateTime? SeciliTarih { get; set; }

        public RezervasyonYonetimiViewModel()
        {
            Rezervasyonlar = new List<Rezervasyon>();
            SahaListesi = new List<SelectListItem>();
        }
    }
}