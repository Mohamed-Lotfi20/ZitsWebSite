using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class SubscriptionModel
    {
        [Required(ErrorMessage = "LicenseTypeId is required.")]
        public int LicenseTypeId { get; set; }
     
        [Required(ErrorMessage = "PricingId is required.")]
        public int PricingId { get; set; }
    }
}
 