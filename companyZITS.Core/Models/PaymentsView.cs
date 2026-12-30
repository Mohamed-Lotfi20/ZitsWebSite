using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public  class PaymentsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int PaymentStatusId { get; set; }
        public string Status_Ar { get; set; }
        public string Status_En { get; set; }
        public int PaymentMethodId { get; set; }
        public string PaymentMethod_Ar { get; set; }
        public string PaymentMethod_En { get; set; }
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public Nullable<System.DateTime> PaymentDate { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string TransactionID { get; set; }
    }
}
