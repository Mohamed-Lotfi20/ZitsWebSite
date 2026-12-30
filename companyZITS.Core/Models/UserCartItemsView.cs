using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class UserCartItemsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public int? ProductId { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public string? ProductURL { get; set; }
        public int? PackageId { get; set; }
        public string? PackageName_Ar { get; set; }
        public string? PackageName_En { get; set; }
        public string? PackageURL { get; set; }
        public Nullable<int> Quantity { get; set; }
        public decimal? ProductPrice { get; set; }
        public decimal? PackagePrice { get; set; }
        public Nullable<decimal> Total { get; set; }
        public bool? IsDeleted {get; set;} 
    }
}
