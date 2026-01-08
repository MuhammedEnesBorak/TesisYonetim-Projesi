namespace HaliSahaApi.Models
{
    public class UserUpdateDto
    {
        public int kullanıcı_id { get; set; }
        public string ad_soyad { get; set; }
        public string email { get; set; }
        public string? telefon { get; set; }
        public string? sifre { get; set; }

        public string? mevki { get; set; } // Ana Mevki

        // *** YENİ EKLENEN ***
        public string? yan_mevki { get; set; } // Yan Mevki
    }
}