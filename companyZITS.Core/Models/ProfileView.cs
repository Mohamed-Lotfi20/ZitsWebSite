using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
  public  class ProfileView
    {
        public int Id { get; set; }
        public int UserTypeId { get; set; }
        public string? FullName { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? PhotoURL { get; set; }
        public string? DefaultLang { get; set; }

    }
}
