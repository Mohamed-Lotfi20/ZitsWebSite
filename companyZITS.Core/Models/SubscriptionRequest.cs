using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class SubscriptionRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RequestId { get; set; }
        public string Serial { get; set; }
        public int LicenseTypeId { get; set; }
        public int PricingId { get; set; }
        public Nullable<int> StatusId { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
    }
}
