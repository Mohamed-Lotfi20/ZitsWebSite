using System.Globalization;

namespace companyZITS.Core.Helpers
{
    public static class LocalizationHelper
    {
        public static bool IsArabic()
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        }
        public static string GetLocalized(this string ar, string en)
        {
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return lang == "ar" ? ar : en;
        }
    }
}
