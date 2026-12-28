using OtoServisSatis.Entities;

namespace OtoServisSatis.WebUI.Models
{
    public class AracListesiViewModel
    {
        public List<Arac> Araclar { get; set; } = new();
        public List<Marka> Markalar { get; set; } = new();
        public int? Marka { get; set; }
        public int? EnFazla { get; set; }
        public string? Sirala { get; set; }
        public bool FiltreVar => Marka is not null || EnFazla is not null;
    }
}
