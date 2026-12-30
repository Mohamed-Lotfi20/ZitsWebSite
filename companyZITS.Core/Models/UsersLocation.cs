using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class UsersLocation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Nullable<decimal> Latitude { get; set; }
        public Nullable<decimal> Longitude { get; set; }
        public Nullable<System.DateTime> LastUpdated { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}
