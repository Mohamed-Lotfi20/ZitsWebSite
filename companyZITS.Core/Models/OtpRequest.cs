using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class OtpRequest
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Otp { get; set; }
        public Nullable<System.DateTime> OtpExpiryDate { get; set; }
        public Nullable<int> AppId { get; set; }
    }
}
