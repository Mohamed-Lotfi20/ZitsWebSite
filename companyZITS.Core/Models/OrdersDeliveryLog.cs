using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public partial class OrdersDeliveryLog
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Nullable<int> DeliveryId { get; set; }
        public Nullable<System.DateTime> CreatedAt { get; set; }
        public Nullable<System.DateTime> RespondedAt { get; set; }
        public Nullable<int> StatusId { get; set; }
    }
}

