namespace HaliSahaApi.Models
{
    public class PuanlamaDto
    {
        public int RezervasyonId { get; set; }
        public int OyVerenId { get; set; } // Puanı veren kişi
        public int OyAlanId { get; set; }  // Puanı alan kişi
        public int Puan { get; set; }      // 1-10 arası
        public string? Yorum { get; set; }
    }
}