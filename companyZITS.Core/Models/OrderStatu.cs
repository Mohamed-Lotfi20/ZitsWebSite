using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class OrderStatu
    {
        public OrderStatu()
        {
            this.Orders = new HashSet<Order>();
        }

        public int Id { get; set; }
        public string Name_Ar { get; set; }
        public string Name_En { get; set; }

        [JsonIgnore]
        public virtual ICollection<Order> Orders { get; set; }
    }
}
