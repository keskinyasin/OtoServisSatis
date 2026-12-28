using System;
using System.ComponentModel.DataAnnotations;

namespace OtoServisSatis.Entities
{
    /// <summary>Ziyaretçinin bir araç için bıraktığı istek. Görüşme sonunda satışa dönüşebilir.</summary>
    public class Talep : IEntity
    {
        public int Id { get; set; }
        public TalepTuru Tur { get; set; }
        public TalepDurumu Durum { get; set; } = TalepDurumu.Yeni;
        public int AracId { get; set; }
        public virtual Arac? Arac { get; set; }
        public int MusteriId { get; set; }
        public virtual Musteri? Musteri { get; set; }
        [StringLength(50)]
        public string? Telefon { get; set; }
        [StringLength(500)]
        public string? Mesaj { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
        public int? SatisId { get; set; }
        public virtual Satis? Satis { get; set; }
    }

    public enum TalepTuru
    {
        [Display(Name = "Bilgi almak istiyorum")]
        Bilgi = 0,
        [Display(Name = "Aracı görmek istiyorum")]
        Gormek = 1,
        [Display(Name = "Satın almak istiyorum")]
        SatinAlma = 2
    }

    public enum TalepDurumu
    {
        Yeni = 0,
        Gorusuluyor = 1,
        Satildi = 2,
        Kapandi = 3
    }
}
