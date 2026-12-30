using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class UsersView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int UserTypeId { get; set; }
        public string FullName { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public int? GovernmentId { get; set; }
        public string? Government_Ar { get; set; }
        public string? Government_En { get; set; }
        public int? CityId { get; set; }
        public string? City_Ar { get; set; }
        public string? City_En { get; set; }
        public string? Address { get; set; }
        public string? Mobile { get; set; }
        public DateTime? InsertDate { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<bool> IsAdmin { get; set; }
        public Nullable<int> InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public Nullable<int> AppId { get; set; }

    }
}
