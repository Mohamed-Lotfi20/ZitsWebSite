using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.ViewModels
{
    public class RegisterVM
    {
        public string Message { get; set; }
        public string Fullname { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public int UserTypeId { get; set; }
        public int? UId { get; set; }
        public int? CityId { get; set; }
        public int? GovernmentId { get; set; }


        public string Token { get; set; }
        public string DefaultLang { get; set; }
        public int? AddressId { get; set; }
    }
}
