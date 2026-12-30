using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public partial class PricingPlan
    {
        public int Id { get; set; }
        public Nullable<int> LicenseTypeId { get; set; }
        public string LicenseTypeName { get; set; }
        public Nullable<decimal> Price { get; set; }
    }
}
