using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class UserCartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? ProductId { get; set; }
        public int? PackageId { get; set; }
        public Nullable<int> Quantity { get; set; }
        //public Nullable<decimal> Price { get; set; }
        //public Nullable<decimal> Total { get; set; }
        //public bool? IsDeleted { get; set; }

        [JsonIgnore]
        public virtual Product Product { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
        [JsonIgnore]
        public virtual Package Package { get; set; }

    }
}
