namespace HaliSahaMVC.Models
{
    // Mesaj Gönderirken
    public class MesajGonderViewModel
    {
        public int RezervasyonId { get; set; }
        public int GonderenId { get; set; }
        public string Mesaj { get; set; }
    }

    // Mesajları Listelerken
    public class MesajListeViewModel
    {
        public int Id { get; set; }
        public string GonderenAd { get; set; }
        public string Mesaj { get; set; }
        public string TarihSaat { get; set; }
        public bool BenimMesajimMi { get; set; }

        // EKSİK OLAN KISIM BUYDU, EKLENDİ:
        public string? ProfilResmi { get; set; }
    }
}