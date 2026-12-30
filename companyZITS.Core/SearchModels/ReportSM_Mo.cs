namespace companyZITS.Core.SearchModels
{
    public class ReportSM_Mo
    {
       public DateTime? StartDay { get; set; }
        public DateTime? EndDay { get; set; }
        public string Serial {  get; set; }
        public DataFilter Filter { get; set; } = DataFilter.None;
    }

    public enum DataFilter
    {
        None,
        CurrentDate,
        Yesterday,
        LastSevenDays,
        LastThirtyDays,
        ThisMonth,
        LastMonth
    }
}
