namespace HaliSahaApi.Models
{
    public class SahaUpdateDto
    {
        public string saha_adi { get; set; }
        public string? konum { get; set; }
        public string adres { get; set; }
        public decimal fiyat { get; set; }
        public int kapasite { get; set; }
        public string? aciklama { get; set; }
    }
}