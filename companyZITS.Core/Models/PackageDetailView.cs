using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class PackageDetailView
    {
        public int Id { get; set; }
        public long RowNo { get; set; }
        public int? PackageId { get; set; }
        public int? ProductId { get; set; }
        public string? PackageName_Ar { get; set; }
        public string? PackageName_En { get; set; }
        public string? ProductName_Ar { get; set; }
        public string? ProductName_En { get; set; }
        public Nullable<decimal> ProductStandardPrice { get; set; }
        public Nullable<decimal> ProductPackagePrice { get; set; }
        public int? Quantity { get; set; }
        public Nullable<decimal> Discount { get; set; }
        public Nullable<decimal> Total { get; set; }
        public Nullable<decimal> PriceDiff { get; set; }
        public string? ImageURL { get; set; }
        [JsonIgnore]
        public virtual Product Product { get; set; }
        [JsonIgnore]
        public virtual Package Package { get; set; }
    }
}
