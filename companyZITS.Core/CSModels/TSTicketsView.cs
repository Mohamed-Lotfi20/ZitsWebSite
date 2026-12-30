using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public class TSTicketsView
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }
        public string? EmpName { get; set; }
        public Nullable<int> DeviceId { get; set; }
        public Nullable<int> TSSId { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public string? ProblemTitle { get; set; }
        public string? ProblemDescription { get; set; }
        public Nullable<bool> IsFreeProblem { get; set; }
        public Nullable<int> TickentStatusId { get; set; }
        public string? StatusName { get; set; }
        public string? Phone { get; set; }
        public string? Person { get; set; }
        public string? Notes { get; set; }
    }
}
