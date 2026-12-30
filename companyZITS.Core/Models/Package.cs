using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class Package
    {
        public Package()
        {
            this.PackageDetails = new HashSet<PackageDetail>(); 
            this.UserCartItems = new HashSet<UserCartItem>();

        }
        public int Id { get; set; }
        public string Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public string Description_Ar { get; set; }
        public string? Description_En { get; set; }
        public decimal? Discount { get; set; }
        //public decimal? TotalBeforeDiscount { get; set; }
        //public decimal? Final { get; set; }
        public string? ImageURL { get; set; }
        public bool? IsValid { get; set; }
        public bool IsDeleted { get; set; }
        [JsonIgnore]
        public virtual ICollection<PackageDetail> PackageDetails { get; set; }
        [JsonIgnore]
        public virtual ICollection<UserCartItem> UserCartItems { get; set; }
    }
}