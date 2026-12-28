namespace OtoServisSatis.WebUI.Demo
{
    /// <summary>
    /// Herkese açık demo ayarları. Yalnızca sunucuda Demo:Enabled = true ile açılır.
    /// Hesaplar giriş sayfasında gösterildiği için bilerek gizli değildir.
    /// </summary>
    public class DemoOptions
    {
        public bool Enabled { get; set; }
        public string AdminEmail { get; set; } = "yonetici@example.com";
        public string AdminPassword { get; set; } = "TekeryaDemo1";
        public string UyeEmail { get; set; } = "uye@example.com";
        public string UyePassword { get; set; } = "TekeryaDemo1";
    }
}
