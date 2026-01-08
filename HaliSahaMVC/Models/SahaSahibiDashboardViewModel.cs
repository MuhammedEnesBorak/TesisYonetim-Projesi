using System.Collections.Generic;

namespace HaliSahaMVC.Models
{

    public class SahaSahibiDashboardViewModel
    {
        public DashboardIstatistikViewModel Istatistikler { get; set; }
        public List<Rezervasyon> BugunkuRezervasyonlar { get; set; }

        public SahaSahibiDashboardViewModel()
        {
            Istatistikler = new DashboardIstatistikViewModel();
            BugunkuRezervasyonlar = new List<Rezervasyon>();
        }
    }
}