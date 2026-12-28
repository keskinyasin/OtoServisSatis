using OtoServisSatis.WebUI.Demo;
using Xunit;

namespace OtoServisSatis.Tests
{
    public class DemoTestleri
    {
        [Theory]
        [InlineData(0, 30, 30)]
        [InlineData(1, 0, 24 * 60)]
        [InlineData(23, 0, 2 * 60)]
        public void Sifirlama_her_gun_utc_01_de_calisir(int saat, int dakika, int beklenenDakika)
        {
            var kalan = DemoSifirlamaServisi.SonrakineKalan(new DateTime(2027, 1, 5, saat, dakika, 0));

            Assert.Equal(beklenenDakika, (int)kalan.TotalMinutes);
        }
    }
}
