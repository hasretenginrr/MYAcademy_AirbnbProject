using System.Globalization;

namespace MYAcademy_AirbnbProject.Localization
{
    // Fiyatlar Euro'dur: seçili dil ne olursa olsun aynı biçimde gösterilir (1.250 €).
    // (ToString("C") para birimini kültürden alır: tr-TR ₺, en-US $ üretirdi; para birimi dile göre değişmemeli.)
    public static class PriceFormat
    {
        private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");

        public static string Euro(decimal amount) => amount.ToString("#,0", TurkishCulture) + " €";
    }
}
