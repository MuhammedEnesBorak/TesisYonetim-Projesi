namespace HaliSahaMVC.Models
{
    public class DashboardIstatistikViewModel
    {
        public decimal BugunkuToplamKazanc { get; set; }

        public int OnaylananRezervasyonSayisi { get; set; }
        public int BekleyenRezervasyonSayisi { get; set; }
        public int IptalEdilenRezervasyonSayisi { get; set; }
        public int ReddedilenRezervasyonSayisi { get; set; }
    }
}