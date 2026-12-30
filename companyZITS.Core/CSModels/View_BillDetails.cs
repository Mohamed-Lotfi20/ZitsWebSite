using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public partial class View_BillDetails
    {
        public int Id { get; set; }
        public int BillId { get; set; }
        public Nullable<int> OrderId { get; set; }
        public string? Name { get; set; }
        public string? Specs { get; set; }
        public string? UnitName { get; set; }
        public Nullable<int> Quantity { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<decimal> Total { get; set; }
        public string? Notes { get; set; }
        public string? Serials { get; set; }
    }
}
