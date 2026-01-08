namespace HaliSahaApi.Models
{
    // Sadece güncellenecek alanları içeren DTO
    public class SahaUpdateDto
    {
        // ID ve Kullanıcı ID'si DTO'da olmaz, URL'den ve güvenlikten gelir.
        public string saha_adi { get; set; }
        public string? konum { get; set; }
        public string adres { get; set; }
        public decimal fiyat { get; set; }
        public int kapasite { get; set; }
        public string? aciklama { get; set; }
    }
}