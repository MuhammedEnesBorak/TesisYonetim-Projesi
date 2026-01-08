namespace HaliSahaMVC.Models
{
    // API'den dönen GÜNCELLENMİŞ JSON verisini karşılamak için.
    public class DashboardIstatistikViewModel
    {
        public decimal BugunkuToplamKazanc { get; set; }

        // "BugunkuRezervasyonSayisi" yerine bu 4 yeni özellik geldi
        public int OnaylananRezervasyonSayisi { get; set; }
        public int BekleyenRezervasyonSayisi { get; set; }
        public int IptalEdilenRezervasyonSayisi { get; set; }
        public int ReddedilenRezervasyonSayisi { get; set; }
    }
}