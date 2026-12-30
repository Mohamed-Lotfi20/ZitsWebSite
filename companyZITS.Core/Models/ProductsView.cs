using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class ProductsView
    {
        public int Id { get; set; }
        public Nullable<long> RowNo { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public string? Specfication_Ar { get; set; }
        public string? Specfication_En { get; set; }
        public int BrandId { get; set; }
        public string? BrandName_Ar { get; set; }
        public string? BrandName_En { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName_Ar { get; set; }
        public string? CategoryName_En { get; set; }
        public int StatusId { get; set; }
        public string? ProductStatusName_Ar { get; set; }
        public string? ProductStatusName_En { get; set; }
        public string? ModelName { get; set; }
        public int? CountryId { get; set; }
        public string? CountryName_Ar { get; set; }
        public string? CountryName_En { get; set; }

        public Nullable<decimal> OldPrice { get; set; }
        public Nullable<decimal> NewPrice { get; set; }
        public Nullable<bool> IsOffer { get; set; }
        public Nullable<bool> IsBestSeller { get; set; }
        public Nullable<bool> IsNewArrival { get; set; }
        public Nullable<System.DateTime> InsertedDate { get; set; }
        public int InsertedUserId { get; set; }
        public string? InsertedUserName { get; set; }

        public Nullable<int> LastModifiedUserId { get; set; }
        public string? LastModifiedUserName { get; set; }

        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
    }
}
