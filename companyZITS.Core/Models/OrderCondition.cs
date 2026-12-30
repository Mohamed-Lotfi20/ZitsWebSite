using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class OrderCondition
    {
        public OrderCondition()
        {
        }

        public int Id { get; set; }
        public string Name_Ar { get; set; }
        public string Name_En { get; set; }

    }
}
