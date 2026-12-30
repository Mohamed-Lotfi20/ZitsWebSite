using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.CSModels
{
    public class CusomersDevice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string? ProcessorId { get; set; }
        public string? HDDId { get; set; }
        public string? MBId { get; set; }
        public string? Serial { get; set; }
        public Nullable<System.DateTime> LastSeen { get; set; }
        public Nullable<System.DateTime> InsertDate { get; set; }
    }
}
