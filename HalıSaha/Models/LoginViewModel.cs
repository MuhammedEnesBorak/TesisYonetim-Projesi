namespace HaliSaha.Models
{
    public class LoginViewModel
    {
        public string Email { get; set; }
        public string Sifre { get; set; }
    }

    public class KullanıcıViewModel
    {
        public int kullanıcı_id { get; set; }
        public string ad_soyad { get; set; }
        public string email { get; set; }
        public string sifre { get; set; }
        public string rol { get; set; }
    }
}
