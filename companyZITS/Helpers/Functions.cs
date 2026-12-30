using companyZITS.EF.Helpers;

namespace companyZITS.Api.Helpers
{
    public class Functions
    {

        private static double ToRadians(double degree)
        {
            return degree * Math.PI / 180.0;
        }

        public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            // Radius of the Earth in kilometers
            const double EarthRadius = 6371.0;

            // Convert degrees to radians
            double lat1Rad = ToRadians(lat1);
            double lon1Rad = ToRadians(lon1);
            double lat2Rad = ToRadians(lat2);
            double lon2Rad = ToRadians(lon2);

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
                var now = DateTime.UtcNow.GetLocalDateTime().Date;
                return now >= fromTime.Value && now <= toTime.Value;
            }

            return false;
        }



    }
}
