using System.ComponentModel.DataAnnotations;
using MYAcademy_AirbnbProject.Constants;

namespace MYAcademy_AirbnbProject.Validation
{
    // Formdan gelen ikon anahtarının CategoryIcons kataloğunda olduğunu doğrular.
    // Boş değer [Required] ile ayrıca kontrol edilir.
    [AttributeUsage(AttributeTargets.Property)]
    public class CategoryIconAttribute : ValidationAttribute
    {
        public CategoryIconAttribute() : base("Geçersiz ikon seçimi.") { }

        public override bool IsValid(object? value) =>
            value is null || (value is string key && CategoryIcons.IsValid(key));
    }
}
