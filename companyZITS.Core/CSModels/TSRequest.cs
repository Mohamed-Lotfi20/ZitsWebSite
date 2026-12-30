using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public class TSRequest
    {
        public int Id { get; set; }
        public string? ClientName { get; set; }
        public string? ClientPhone { get; set; }
        public string? Address { get; set; }
        public string? Reason { get; set; }

    }
}
