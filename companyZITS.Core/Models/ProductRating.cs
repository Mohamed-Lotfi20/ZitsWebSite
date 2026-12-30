using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ProductRating
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Nullable<int> ProductId { get; set; }
        public Nullable<int> Rating { get; set; }

        [JsonIgnore]
        public virtual Product Product { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }

    }
}
