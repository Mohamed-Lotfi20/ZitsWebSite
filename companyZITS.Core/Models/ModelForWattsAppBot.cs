using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ModelForWattsAppBot
    {
        public int NoId { get; set; }
        public string NumberPhone { get; set; }
        public string Otp {  get; set; }
        public DateTime date { get; set; }
        public string message { get; set; }
    }
}
