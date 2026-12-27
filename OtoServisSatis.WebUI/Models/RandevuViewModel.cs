using System.ComponentModel.DataAnnotations;

namespace OtoServisSatis.WebUI.Models
{
    public class RandevuViewModel : IValidatableObject
    {
        public const int IlkSaat = 9;
        public const int SonSaat = 17;

        [Display(Name = "Gün"), DataType(DataType.Date), Required(ErrorMessage = "{0} seçilmeli!")]
        public DateTime? Gun { get; set; }

        [Display(Name = "Saat"), Range(IlkSaat, SonSaat, ErrorMessage = "Listeden bir saat seç!")]
        public int Saat { get; set; } = IlkSaat;

        [Display(Name = "Plaka"), StringLength(15), Required(ErrorMessage = "{0} boş bırakılamaz!")]
        public string AracPlaka { get; set; } = "";

        [Display(Name = "Marka ve model"), StringLength(100), Required(ErrorMessage = "{0} boş bırakılamaz!")]
        public string AracBilgisi { get; set; } = "";

        [Display(Name = "Aracın sorunu"), StringLength(500), Required(ErrorMessage = "{0} boş bırakılamaz!")]
        public string Sorun { get; set; } = "";

        public DateTime Tarih => (Gun ?? DateTime.MinValue).Date.AddHours(Saat);

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Gun is null)
            {
                yield break;
            }
            if (Tarih <= DateTime.Now)
            {
                yield return new ValidationResult("Geçmiş bir zamana randevu alınamaz!", new[] { nameof(Gun) });
            }
            if (Tarih > DateTime.Today.AddMonths(3))
            {
                yield return new ValidationResult("En fazla 3 ay sonrasına randevu alınabilir!", new[] { nameof(Gun) });
            }
            if (Gun.Value.DayOfWeek == DayOfWeek.Sunday)
            {
                yield return new ValidationResult("Pazar günleri kapalıyız!", new[] { nameof(Gun) });
            }
        }
    }
}
