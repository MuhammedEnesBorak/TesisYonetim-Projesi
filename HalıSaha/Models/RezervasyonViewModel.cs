namespace HaliSaha.Models
{
    public class RezervasyonViewModel
    {
        public int saha_id { get; set; }
        public int kullanıcı_id { get; set; }
        public DateTime tarih { get; set; }
        public TimeSpan baslangic_saat { get; set; }
        public TimeSpan bitis_saat { get; set; }
        public string durum { get; set; }
    }
}
