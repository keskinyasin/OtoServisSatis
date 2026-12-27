using OtoServisSatis.Entities;
using System.Globalization;

namespace OtoServisSatis.WebUI.Utils
{
    public static class FormatExtensions
    {
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        public static string ToTl(this decimal tutar) => tutar.ToString("N0", Turkce) + " ₺";

        public static string Metin(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Onaylandi => "Onaylandı",
            RandevuDurumu.Reddedildi => "Reddedildi",
            _ => "Bekliyor"
        };

        public static string Renk(this RandevuDurumu durum) => durum switch
        {
            RandevuDurumu.Onaylandi => "text-bg-success",
            RandevuDurumu.Reddedildi => "text-bg-danger",
            _ => "text-bg-warning"
        };
    }
}
