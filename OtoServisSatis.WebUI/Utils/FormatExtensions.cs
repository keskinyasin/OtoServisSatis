using OtoServisSatis.Entities;
using System.Globalization;

namespace OtoServisSatis.WebUI.Utils
{
    public static class FormatExtensions
    {
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        public static string ToTl(this decimal tutar) => tutar.ToString("N0", Turkce) + " ₺";

        /// <summary>Fotoğrafı olmayan araç için temsili görseli verir.</summary>
        public static string ResimYolu(this string? resim) =>
            "/Img/Cars/" + (string.IsNullOrEmpty(resim) ? "fotograf-yok.svg" : resim);

        public static string Metin(this TalepTuru tur) => tur switch
        {
            TalepTuru.Gormek => "Görmek istiyor",
            TalepTuru.SatinAlma => "Satın almak istiyor",
            _ => "Bilgi istiyor"
        };

        public static string Metin(this TalepDurumu durum) => durum switch
        {
            TalepDurumu.Gorusuluyor => "Görüşülüyor",
            TalepDurumu.Satildi => "Satıldı",
            TalepDurumu.Kapandi => "Kapandı",
            _ => "Yeni"
        };

        public static string Renk(this TalepDurumu durum) => durum switch
        {
            TalepDurumu.Gorusuluyor => "text-bg-info",
            TalepDurumu.Satildi => "text-bg-success",
            TalepDurumu.Kapandi => "text-bg-secondary",
            _ => "text-bg-warning"
        };

        public static string Metin(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Onaylandi => "Onaylandı",
            RandevuDurumu.Reddedildi => "Reddedildi",
            RandevuDurumu.IptalEdildi => "İptal edildi",
            RandevuDurumu.ServiseAlindi => "Servise alındı",
            _ => "Onay bekliyor"
        };

        public static string Renk(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Onaylandi => "text-bg-success",
            RandevuDurumu.Reddedildi => "text-bg-danger",
            RandevuDurumu.IptalEdildi => "text-bg-secondary",
            RandevuDurumu.ServiseAlindi => "text-bg-info",
            _ => "text-bg-warning"
        };

        /// <summary>Üyenin Hesabım sayfasındaki kutunun rengi.</summary>
        public static string KutuRengi(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Onaylandi => "alert-success",
            RandevuDurumu.Reddedildi => "alert-danger",
            RandevuDurumu.IptalEdildi => "alert-secondary",
            RandevuDurumu.ServiseAlindi => "alert-info",
            _ => "alert-warning"
        };

        public static string UyeAciklamasi(this Randevu randevu) => randevu.Durum switch
        {
            RandevuDurumu.Onaylandi => "Seni bekliyoruz. Aracını bu gün ve saatte servise getir.",
            RandevuDurumu.Reddedildi => "Bu saat için randevu veremedik. Başka bir saat seçip yeniden isteyebilirsin.",
            RandevuDurumu.IptalEdildi => "Bu randevuyu iptal ettin.",
            RandevuDurumu.ServiseAlindi when randevu.Servis?.ServistenCikisTarihi is DateTime teslim =>
                $"Servis kaydın açıldı. Tahmini teslim tarihi: {teslim:dd.MM.yyyy}.",
            RandevuDurumu.ServiseAlindi => "Servis kaydın açıldı. Teslim tarihi belli olunca burada yazacak.",
            _ => "Talebin bize ulaştı. Onaylanınca bu kutu yeşile döner."
        };
    }
}
