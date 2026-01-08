using System.Collections.Generic;

namespace HaliSahaMVC.Models
{
    // Bu, /SahaSahibi/Index sayfasına göndereceğimiz ana modeldir.
    // Hem istatistikleri hem de rezervasyon listesini içinde barındırır.
    public class SahaSahibiDashboardViewModel
    {
        public DashboardIstatistikViewModel Istatistikler { get; set; }
        public List<Rezervasyon> BugunkuRezervasyonlar { get; set; }

        // Constructor (Yapıcı Metot)
        // Bu, View tarafında "Model.Istatistikler null" hatası almamızı engeller.
        public SahaSahibiDashboardViewModel()
        {
            Istatistikler = new DashboardIstatistikViewModel();
            BugunkuRezervasyonlar = new List<Rezervasyon>();
        }
    }
}