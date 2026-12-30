namespace companyZITS.EF.Helpers
{
    public static class DistanceHelper
    {
        /// <summary>
        /// تقدير مسافة القيادة بالكيلومتر (عادة أطول من الخط المستقيم)
        /// </summary>
        public static double? EstimateDrivingDistanceKm(double? straightDistanceKm)
        {
            if (!straightDistanceKm.HasValue)
                return null;

            return Math.Round(straightDistanceKm.Value * 1.2, 2);
        }

        /// <summary>
        /// نص مسافة القيادة
        /// </summary>
        public static string EstimateDrivingDistanceText(double? straightDistanceKm)
        {
            var distance = EstimateDrivingDistanceKm(straightDistanceKm);

            return distance.HasValue
                ? $"{distance.Value:0.##} km"
                : null;
        }

        /// <summary>
        /// مسافة القيادة بالمتر
        /// </summary>
        public static int? EstimateDrivingDistanceValue(double? straightDistanceKm)
        {
            var distance = EstimateDrivingDistanceKm(straightDistanceKm);

            return distance.HasValue
                ? (int)Math.Round(distance.Value * 1000)
                : (int?)null;
        }

        /// <summary>
        /// مدة القيادة كنص (بمتوسط سرعة 40 كم/س)
        /// </summary>
        public static string EstimateDurationText(double? straightDistanceKm)
        {
            var distance = EstimateDrivingDistanceKm(straightDistanceKm);

            if (!distance.HasValue)
                return null;

            var minutes = (int)Math.Round(distance.Value / 40.0 * 60);

            if (minutes < 60)
                return minutes == 1
                    ? "1 min"
                    : $"{minutes} mins";

            var hours = minutes / 60;
            var remainingMinutes = minutes % 60;

            var hourText = hours == 1 ? "1 hour" : $"{hours} hours";

            if (remainingMinutes == 0)
                return hourText;

            var minuteText = remainingMinutes == 1
                ? "1 min"
                : $"{remainingMinutes} mins";

            return $"{hourText} {minuteText}";
        }

        /// <summary>
        /// مدة القيادة بالثواني
        /// </summary>
        public static int? EstimateDurationValue(double? straightDistanceKm)
        {
            var distance = EstimateDrivingDistanceKm(straightDistanceKm);

            return distance.HasValue
                ? (int)Math.Round(distance.Value / 40.0 * 3600)
                : (int?)null;
        }
    }
}
