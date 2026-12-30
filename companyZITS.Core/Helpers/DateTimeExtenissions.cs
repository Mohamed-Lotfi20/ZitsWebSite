namespace companyZITS.Core.Helpers
{
    public static class DateTimeExtenissions
    {
        public static DateTime GetLocalDateTime(this DateTime date)
        {
            DateTime dt = DateTime.UtcNow;
            dt = dt.AddHours(2);
            return dt;
        }
        public static DateTime? NormalizeSqlDate(DateTime? date)
        {
            if (!date.HasValue || date.Value <= DateTime.MinValue || date.Value < new DateTime(1753, 1, 1))
                return null;

            return date;
        }
    }
}
