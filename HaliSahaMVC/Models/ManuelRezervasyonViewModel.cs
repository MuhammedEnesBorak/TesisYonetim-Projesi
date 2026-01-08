using Microsoft.AspNetCore.Mvc.Rendering; 
using System;
using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
 
    public class ManuelRezervasyonViewModel
    {
        // FORM GÖNDERME (POST) 

        public int SecilenKullaniciId { get; set; }
        public int SecilenSahaId { get; set; }

        public DateTime SecilenTarih { get; set; }
        public TimeSpan SecilenSaat { get; set; }


        // SAYFAYI DOLDURMA (GET)

        public List<SelectListItem> SahalarimListesi { get; set; }

        public List<SelectListItem> MusterilerListesi { get; set; }

        public ManuelRezervasyonViewModel()
        {
            SahalarimListesi = new List<SelectListItem>();
            MusterilerListesi = new List<SelectListItem>();
            SecilenTarih = DateTime.Today; 
        }
    }
}