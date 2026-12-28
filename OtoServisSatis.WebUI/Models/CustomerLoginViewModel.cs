using System.ComponentModel.DataAnnotations;

namespace OtoServisSatis.WebUI.Models
{
    public class CustomerLoginViewModel
    {
        [Display(Name = "E-posta"), StringLength(50),Required(ErrorMessage ="{0} Boş Bırakılamaz")]
        public string Email { get; set; }
        [Display(Name = "Şifre"), StringLength(50), Required(ErrorMessage = "{0} Boş Bırakılamaz")]
        public string Sifre { get; set; }
        [Display(Name = "7 gün girişli kal")]
        public bool BeniHatirla { get; set; }
    }
}
