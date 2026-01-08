namespace HaliSahaApi.Models
{
    public class PuanlamaDto
    {
        public int RezervasyonId { get; set; }
        public int OyVerenId { get; set; } 
        public int OyAlanId { get; set; }  
        public int Puan { get; set; }  
        public string? Yorum { get; set; }
    }
}