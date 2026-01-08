using Microsoft.AspNetCore.Mvc.Rendering; // SelectListItem için eklendi
using System;
using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    // Bu ViewModel, Manuel Rezervasyon Ekleme sayfasını (GET)
    // doldurmak ve o sayfadan veriyi (POST) almak için kullanılacak.
    public class ManuelRezervasyonViewModel
    {
        // --- FORM GÖNDERME (POST) İÇİN KULLANILACAK ---

        public int SecilenKullaniciId { get; set; }
        public int SecilenSahaId { get; set; }

        // Tarih ve Saati ayrı ayrı almak daha kolay yönetilir.
        public DateTime SecilenTarih { get; set; }
        public TimeSpan SecilenSaat { get; set; }


        // --- SAYFAYI DOLDURMA (GET) İÇİN KULLANILACAK ---

        // Saha sahibinin kendi sahalarını (örn: "Saha 1", "Saha 2")
        // <select> listesinde göstermek için.
        public List<SelectListItem> SahalarimListesi { get; set; }

        // Tüm müşterileri (örn: "Ahmet Yılmaz", "Veli Demir")
        // <select> listesinde göstermek için.
        public List<SelectListItem> MusterilerListesi { get; set; }


        // Constructor (Yapıcı Metot) - Hata almamak için listeleri başlatır
        public ManuelRezervasyonViewModel()
        {
            SahalarimListesi = new List<SelectListItem>();
            MusterilerListesi = new List<SelectListItem>();
            SecilenTarih = DateTime.Today; // Tarih seçici bugünden başlasın
        }
    }
}