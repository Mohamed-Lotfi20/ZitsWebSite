using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class EMRatesView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhotoURL { get; set; }
        public int MenuId { get; set; }
        public string? Serial { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public string? Comment { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
    }
}
