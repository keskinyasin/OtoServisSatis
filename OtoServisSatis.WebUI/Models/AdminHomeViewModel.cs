using OtoServisSatis.Entities;

namespace OtoServisSatis.WebUI.Models
{
    public class AdminHomeViewModel
    {
        public int SatistakiArac { get; set; }
        public int Musteri { get; set; }
        public int BuAykiSatis { get; set; }
        public decimal BuAykiCiro { get; set; }
        public int ServistekiArac { get; set; }
        public int YeniTalep { get; set; }
        public int BekleyenRandevu { get; set; }
        public List<Satis> SonSatislar { get; set; } = new();
        public List<Servis> SonServisler { get; set; } = new();
    }
}
