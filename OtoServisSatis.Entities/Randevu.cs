using System;
using System.ComponentModel.DataAnnotations;

namespace OtoServisSatis.Entities
{
    public class Randevu : IEntity
    {
        public int Id { get; set; }
        [Display(Name = "Üye")]
        public int KullaniciId { get; set; }
        [Display(Name = "Üye")]
        public virtual Kullanici? Kullanici { get; set; }
        [Display(Name = "Randevu Tarihi")]
        public DateTime Tarih { get; set; }
        [StringLength(15), Display(Name = "Plaka")]
        public string AracPlaka { get; set; } = "";
        [StringLength(100), Display(Name = "Araç")]
        public string AracBilgisi { get; set; } = "";
        [StringLength(500)]
        public string Sorun { get; set; } = "";
        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
        // Araç servise alınınca açılan kayıt. Üye tahmini teslim tarihini buradan görür.
        public int? ServisId { get; set; }
        public virtual Servis? Servis { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}
