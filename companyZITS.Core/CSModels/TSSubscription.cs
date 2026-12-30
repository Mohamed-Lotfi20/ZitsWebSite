using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public class TSSubscription
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Nullable<int> EmployeeId { get; set; }
        public Nullable<int> DeviceId { get; set; }
        public Nullable<int> Month { get; set; }
        public Nullable<int> Year { get; set; }
        public Nullable<System.DateTime> SubscripeDate { get; set; }
        public Nullable<bool> IsInFreeTSPeriod { get; set; }
        public Nullable<bool> IsFreeProblems { get; set; }
        public Nullable<bool> Collected { get; set; }
        public Nullable<System.DateTime> CollectingDate { get; set; }
        public Nullable<decimal> CollectedValue { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
    }
}
