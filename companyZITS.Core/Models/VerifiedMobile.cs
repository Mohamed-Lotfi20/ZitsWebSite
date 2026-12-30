using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class CheckVerified: SendNumberPhoneModel
    {
        public string otp { get; set; }
    }

    public class SendNumberPhoneModel
    {
        [Phone(ErrorMessage = "Invalid Mobile Number.")]
        public string Phone { get; set; }
    }
}
