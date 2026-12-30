using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class CurrentServicesView
    {
        public int Id { get; set; }
        public long? RowNo { get; set; }
        public string? Title_Ar { get; set; }
        public string? Title_En { get; set; }
        public string? SubTitle_Ar { get; set; }
        public string? SubTitle_En { get; set; }
        public string? IconUrl {  get; set; }
        public string? Url {  get; set; }
    }
}
