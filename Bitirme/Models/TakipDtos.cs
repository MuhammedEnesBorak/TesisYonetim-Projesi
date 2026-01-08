namespace HaliSahaApi.Models
{
    public class TakipIslemDto
    {
        public int TakipEdenId { get; set; }
        public int TakipEdilenId { get; set; }
    }

    public class TakipciListesiDto
    {
        public int KullaniciId { get; set; } // Listelenen kişinin ID'si
        public string AdSoyad { get; set; }
        public string Mevki { get; set; }
    }
}