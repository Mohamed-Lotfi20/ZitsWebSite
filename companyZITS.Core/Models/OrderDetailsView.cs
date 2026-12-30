using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class OrderDetailsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public Nullable<System.DateTime> DeliveryDate { get; set; }
        public int ProductId { get; set; }
        public string Name_Ar { get; set; }
        public string Name_En { get; set; }
        public Nullable<int> Quantity { get; set; }
        public Nullable<decimal> UnitPrice { get; set; }
        public Nullable<decimal> TotalPrice { get; set; }
        public string? PhotoURL { get; set; }

    }
}
