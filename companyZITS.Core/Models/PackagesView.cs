using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class PackagesView
    {
        public int Id { get; set; }
        public long RowNo { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public string? Description_Ar { get; set; }
        public string? Description_En { get; set; }
        public string? ImageURL { get; set; }
        public decimal? Discount { get; set; }
        public decimal? TotalBeforeDiscount { get; set; }
        public decimal? Final { get; set; }
        public bool? IsValid { get; set; }
    }
}