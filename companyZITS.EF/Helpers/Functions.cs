using companyZITS.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.EF.Helpers
{
    public class Functions
    {

        private static double ToRadians(double degree)
        {
            return degree * Math.PI / 180.0;
        }

        public static double? CalculateDistance(double? lat1, double? lon1, double? lat2, double? lon2)
        {
            if (lat1 == null || lon1 == null || lat2 == null || lon2 == null)
                return null;
            // Radius of the Earth in kilometers
            const double EarthRadius = 6371.0;

            // Convert degrees to radians
            double lat1Rad = ToRadians(lat1.Value);
            double lon1Rad = ToRadians(lon1.Value);
            double lat2Rad = ToRadians(lat2.Value);
            double lon2Rad = ToRadians(lon2.Value);

            // Difference between latitudes and longitudes
            double dLat = lat2Rad - lat1Rad;
            double dLon = lon2Rad - lon1Rad;

            // Haversine formula
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            // Distance in kilometers
            double distance = EarthRadius * c;

            return distance;
        }

        public static bool CheckIfClosed(TimeSpan? FromTime, TimeSpan? ToTime, bool? IsOpen)
        {
            DateTime now = DateTime.Now.GetLocalDateTime();

            if (IsOpen == false)
                return true;

            if (FromTime == null || ToTime == null)
                return false;

            DateTime fromDateTime;
            DateTime toDateTime;

            if (FromTime <= ToTime)
            {
                // ساعات العمل في نفس اليوم (مثلاً من 9 صباحاً إلى 5 مساءً)
                fromDateTime = now.Date.Add(FromTime.Value);
                toDateTime = now.Date.Add(ToTime.Value);
            }
            else
            {
                // ساعات العمل بتعدي منتصف الليل (مثلاً من 10 صباحاً إلى 3 صباحاً تاني يوم)
                fromDateTime = now.Date.Add(FromTime.Value);
                toDateTime = now.Date.AddDays(1).Add(ToTime.Value);

                // لو الوقت الحالي بعد منتصف الليل وقبل ToTime، نخصم يوم من fromDateTime عشان نمسك الفترة الصح
                if (now.TimeOfDay < ToTime.Value)
                    fromDateTime = fromDateTime.AddDays(-1);
            }

            // لو الوقت الحالي خارج فترة العمل، يبقى مقفول
            return !(now >= fromDateTime && now < toDateTime);
        }


        public static Boolean CheckIsOffer(DateTime? fromTime, DateTime? toTime)
        {
            if (fromTime.HasValue && toTime.HasValue)
            {
                var now = DateTime.UtcNow.GetLocalDateTime();
                return now >= fromTime.Value && now <= toTime.Value;
            }

            return false;
        }


        public static string GetSubscriptionMessage(bool isArabic, bool isExpired)
        {
            if (isExpired)
            {
                return isArabic
                    ? "⚠️ إشعار بانتهاء الاشتراك\n\nعميلنا العزيز،\nانتهى اشتراكك في *Menuhat*.\n\n🔒 تم إخفاء قائمتك مؤقتًا.\n📌 برجاء تجديد الاشتراك لإعادة تفعيل القائمة."
                    : "⚠️ Subscription Expired\n\nDear Customer,\nYour *Menuhat* subscription has ended.\n\n🔒 Your menu has been temporarily hidden.\n📌 Please renew your subscription to restore it.";
            }
            else
            {
                return isArabic
                    ? "✅ تم تجديد الاشتراك بنجاح\n\nعميلنا العزيز،\nشكراً لتجديد اشتراكك في *Menuhat*.\n\n🔓 قائمتك عادت للعمل وهي متاحة الآن لعملائك.\nنتمنى لك مزيداً من النجاح 🌟"
                    : "✅ Subscription Renewed Successfully\n\nDear Customer,\nThank you for renewing your *Menuhat* subscription.\n\n🔓 Your menu is now active and visible to your customers.\nWishing you continued success 🌟";
            }
        }

        public static string RemoveCountryCode(string mobile)
        {
            if (string.IsNullOrEmpty(mobile)) return mobile;
            return mobile.StartsWith("2") ? mobile.Substring(1) : mobile;
        }


        public static string RandomSerial()
        {
            Random random = new();
            string serial = random.Next(10000000, 99999999).ToString();
            return serial;
        }
    }
}
