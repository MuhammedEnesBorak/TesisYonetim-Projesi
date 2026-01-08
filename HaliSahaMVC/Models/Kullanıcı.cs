namespace HaliSahaMVC.Models
{
    public class Kullanıcı
    {
        public int kullanıcı_id { get; set; }
        public string? ad_soyad { get; set; }
        public string? email { get; set; }
        public string? telefon { get; set; }
        public string? sifre { get; set; }
        public string? rol { get; set; }

        public string? mevki { get; set; }
        public string? yan_mevki { get; set; }
        public int? yetenek_puani { get; set; }

        // İstatistikler (EKLENDİ)
        public double? OrtalamaPuan { get; set; }
        public int? OySayisi { get; set; }

        // Profil resmi
        public string? profil_resmi { get; set; }
    }
}