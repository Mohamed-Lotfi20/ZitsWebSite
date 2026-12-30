using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public class View_Bills
    {
        public int Id { get; set; }
        public string? Serial { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public string? ClientName { get; set; }
        public string? ClientAddress { get; set; }
        public string? ClientPhone { get; set; }
        public string? ClientMobil1 { get; set; }
        public string? ClientMobil2 { get; set; }
        public Nullable<decimal> OrderTotal { get; set; }
        public Nullable<decimal> OrderVisit { get; set; }
        public Nullable<decimal> OrderFinal { get; set; }
        public Nullable<decimal> Paid { get; set; }
        public Nullable<decimal> Rest { get; set; }
        public Nullable<int> ClientId { get; set; }
        public Nullable<int> OrderId { get; set; }
    }
}
