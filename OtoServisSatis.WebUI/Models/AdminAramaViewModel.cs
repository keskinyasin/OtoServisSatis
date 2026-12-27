using OtoServisSatis.Entities;

namespace OtoServisSatis.WebUI.Models
{
    public class AdminAramaViewModel
    {
        public List<Arac> Araclar { get; set; } = new();
        public List<Musteri> Musteriler { get; set; } = new();
        public List<Servis> Servisler { get; set; } = new();
        public int Toplam => Araclar.Count + Musteriler.Count + Servisler.Count;
    }
}
