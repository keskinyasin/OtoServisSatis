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

        public static string Metin(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Onaylandi => "Onaylandı",
            RandevuDurumu.Reddedildi => "Reddedildi",
            RandevuDurumu.IptalEdildi => "İptal edildi",
            _ => "Bekliyor"
        };

        public static string Renk(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Onaylandi => "text-bg-success",
            RandevuDurumu.Reddedildi => "text-bg-danger",
            RandevuDurumu.IptalEdildi => "text-bg-secondary",
            _ => "text-bg-warning"
        };
    }
}
