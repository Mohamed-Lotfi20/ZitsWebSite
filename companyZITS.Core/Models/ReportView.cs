using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ReportView
    {
        public Nullable<long> Id { get; set; }
        public DateTime ? OrderDay { get; set; }
        public Nullable<int> MenuId { get; set; }
        public string? MenuName { get; set; }
        public string? MenuName_En { get; set; }
        public Nullable<int> OrderCount { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<int> CustomerCount { get; set; }
        public Nullable<int> TopItemId { get; set; }
        public string? TopItemName { get; set; }
        public string? TopItemName_En { get; set; }
        public Nullable<int> TopItemCount { get; set; }
        public Nullable<int> PeakHour { get; set; }

    }
}
