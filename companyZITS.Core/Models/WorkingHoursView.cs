using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class WorkingHoursView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public string Day_Ar { get; set; }
        public string Day_En { get; set; }
        public string FromHour { get; set; }
        public string ToHour { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public Nullable<int> InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
    }
}
