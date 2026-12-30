using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Api.CSModels
{
    public class Bill
    {
        public int Id { get; set; }
        public string Serial { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public Nullable<int> ClientId { get; set; }
        public Nullable<decimal> OrderTotal { get; set; }
        public Nullable<decimal> OrderVisit { get; set; }
        public Nullable<decimal> OrderFinal { get; set; }
        public Nullable<decimal> Paid { get; set; }
        public Nullable<decimal> Rest { get; set; }
        public Nullable<int> OrderId { get; set; }

        
        //public virtual Customer Customer { get; set; }
        //public virtual Order Order { get; set; }
    }
}
