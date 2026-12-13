using System.Globalization;

namespace MYAcademy_AirbnbProject.Localization
{
    // Fiyatlar TL'dir: seçili dil ne olursa olsun Türk biçimiyle gösterilir.
    // (de-DE kültürü "1.250,00 €", en-US "$1,250.00" üretirdi; para birimi dile göre değişmemeli.)
    public static class PriceFormat
    {
        private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");

        public static string Tl(decimal amount) => amount.ToString("#,0", TurkishCulture) + " ₺";
    }
}
