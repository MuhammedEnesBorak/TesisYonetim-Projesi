using System;

namespace HaliSahaApi.Models
{
    // 1. Mesaj Gönderirken Kullanılacak Paket
    public class MesajGonderDto
    {
        public int RezervasyonId { get; set; }
        public int GonderenId { get; set; }
        public string Mesaj { get; set; }
    }

    // 2. Mesajları Listelerken Kullanılacak Paket
    public class MesajListeDto
    {
        public int Id { get; set; }
        public string GonderenAd { get; set; }
        public string Mesaj { get; set; }
        public string TarihSaat { get; set; }
        public bool BenimMesajimMi { get; set; }

        // YENİ EKLENEN
        public string? ProfilResmi { get; set; }
    }
}