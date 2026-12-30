using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public class View_OrdersBills
    {
        public int Id { get; set; }
        public string? Serial { get; set; }
        public Nullable<System.DateTime> BillDate { get; set; }
        public Nullable<int> ClientId { get; set; }
        public Nullable<int> OrderId { get; set; }
        public System.DateTime InsertDate { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public Nullable<int> ActivityId { get; set; }
        public string? ActivityTypeName { get; set; }
        public Nullable<int> OrderStatusId { get; set; }
        public string? OrderStatusName { get; set; }
        public string? ClientName { get; set; }
        public string? ClientAddress { get; set; }
        public string? ClientPhone { get; set; }
        public string? ClientMobil1 { get; set; }
        public string? ClientMobil2 { get; set; }
        public Nullable<System.DateTime> ScheduledDate { get; set; }
        public string? SetupEmployee { get; set; }
        public Nullable<int> SetupEmployeeId { get; set; }
        public Nullable<decimal> VisitValue { get; set; }
        public Nullable<decimal> OrderValue { get; set; }
        public Nullable<decimal> OrderTotal { get; set; }
        public Nullable<decimal> OrderDeposite { get; set; }
        public Nullable<decimal> OrderRest { get; set; }
        public Nullable<decimal> EmployeeAdvence { get; set; }
        public Nullable<decimal> EmployeeExpences { get; set; }
        public Nullable<System.DateTime> SetupDate { get; set; }
        public Nullable<decimal> EmployeeRest { get; set; }
        public int UserId { get; set; }
        public string? SalesEmployee { get; set; }
    }
}
