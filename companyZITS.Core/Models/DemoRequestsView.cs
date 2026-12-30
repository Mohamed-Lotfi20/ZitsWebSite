using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class DemoRequestsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ActivityType { get; set; }
        public string CompanyName { get; set; }
        public string ProgramName { get; set; }
        public Nullable<bool> IsDone { get; set; }
    }
}
