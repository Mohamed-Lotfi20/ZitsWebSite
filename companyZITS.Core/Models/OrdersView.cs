using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class OrdersView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public Nullable<int> OrderCode { get; set; }
        public int OrderStutusId { get; set; }
        public string Status_Ar { get; set; }
        public string Status_En { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public string ClientPhone { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public Nullable<decimal> TotalAmount { get; set; }
        public Nullable<System.DateTime> DeliveryDate { get; set; }
        public string Notes { get; set; }
        public int GovernmentId { get; set; }
        public string GovernmentName_Ar { get; set; }
        public string GovernmentName_En { get; set; }
        public int CityId { get; set; }
        public string CitiyName_Ar { get; set; }
        public string CityName_En { get; set; }
        public string Address { get; set; }
    }
}
