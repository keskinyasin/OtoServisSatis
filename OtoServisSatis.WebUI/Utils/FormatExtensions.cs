using System.Globalization;

namespace OtoServisSatis.WebUI.Utils
{
    public static class FormatExtensions
    {
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        public static string ToTl(this decimal tutar) => tutar.ToString("N0", Turkce) + " ₺";
    }
}
