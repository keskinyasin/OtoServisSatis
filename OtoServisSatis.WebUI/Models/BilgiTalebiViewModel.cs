using OtoServisSatis.Entities;
using System.ComponentModel.DataAnnotations;

namespace OtoServisSatis.WebUI.Models
{
    public class BilgiTalebiViewModel
    {
        public int AracId { get; set; }

        [Display(Name = "Ne istiyorsun?"), EnumDataType(typeof(TalepTuru), ErrorMessage = "Listeden birini seç!")]
        public TalepTuru Tur { get; set; }

        [Display(Name = "Ad"), StringLength(50), Required(ErrorMessage = "{0} boş bırakılamaz!")]
        public string Adi { get; set; } = "";

        [Display(Name = "Soyad"), StringLength(50), Required(ErrorMessage = "{0} boş bırakılamaz!")]
        public string Soyadi { get; set; } = "";

        [Display(Name = "E-posta"), StringLength(50), Required(ErrorMessage = "{0} boş bırakılamaz!"), EmailAddress(ErrorMessage = "Geçerli bir e-posta yaz!")]
        public string Email { get; set; } = "";

        [Display(Name = "Telefon"), StringLength(50), Required(ErrorMessage = "{0} boş bırakılamaz!")]
        public string Telefon { get; set; } = "";

        [Display(Name = "Sorun ya da notun"), StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir!")]
        public string? Notlar { get; set; }
    }
}
