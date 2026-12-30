using System.ComponentModel;

namespace companyZITS.Core.SearchModels
{
    public class ReportSM
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Serial { get; set; }
        public DateFilterType DateFilter { get; set; } = DateFilterType.None;
        public bool ExportAsExcel {  get; set; }
    }
    public enum DateFilterType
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
