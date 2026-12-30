using companyZITS.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class Contacts
    {
        public int Id { get; set; }
        public string? Mobile { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public Nullable<int> UserMenuId { get; set; }
        public Nullable<int> UserId { get; set; }
        public string? ClientId { get; set; }
        public Nullable<int> CityId { get; set; }
        public Nullable<int> GovernmentId { get; set; }

    }
}