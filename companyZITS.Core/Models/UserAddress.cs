using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class UserAddress
    {
        public UserAddress()
        {

        }
        public int Id { get; set; }
        public Nullable<int> UserId { get; set; }
        public int GovernmentId { get; set; }
        public int CityId { get; set; }
        public string? Address { get; set; }
        public Nullable<bool> IsDeleted { get; set; }

        [JsonIgnore]
        public virtual City City { get; set; }
        [JsonIgnore]
        public virtual Government Government { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}
