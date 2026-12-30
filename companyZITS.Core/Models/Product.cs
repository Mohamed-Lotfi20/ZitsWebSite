using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace companyZITS.Core.Models
{
    public class Product
    {
        public Product()
        {
            this.OrderDetails = new HashSet<OrderDetail>();
            this.ProductImages = new HashSet<ProductImage>();
            this.ProductRatings = new HashSet<ProductRating>();
            this.UPFavorites = new HashSet<UPFavorite>();
            this.UserCartItems = new HashSet<UserCartItem>();
            this.PackageDetails = new HashSet<PackageDetail>();
        }

        public int Id { get; set; }
        public string? Name_Ar { get; set; }
        public string? Name_En { get; set; }
        public string? Specfication_Ar { get; set; }
        public string? Specfication_En { get; set; }
        public int BrandId { get; set; }
        public int CategoryId { get; set; }
        public int StatusId { get; set; }
        public string? ModelName { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public int? CountryId { get; set; }
        public decimal? OldPrice { get; set; }
        public decimal? NewPrice { get; set; }
        public bool? IsOffer { get; set; }
        public bool? IsBestSeller { get; set; }
        public bool? IsNewArrival { get; set; }
        public bool? IsValid { get; set; }

        [JsonIgnore]
        public DateTime? InsertedDate { get; set; }
        [JsonIgnore]
        public int InsertedUserId { get; set; }
        [JsonIgnore]
        public int? LastModifiedUserId { get; set; }
        [JsonIgnore]
        public DateTime? LastModifiedDate { get; set; }
        public bool? IsDeleted { get; set; }

        [JsonIgnore]
        public virtual Brand Brand { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProductImage> ProductImages { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProductRating> ProductRatings { get; set; }
        [JsonIgnore]
        public virtual ProductStatus ProductStatus { get; set; }
        [JsonIgnore]
        public virtual Category Category { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
        [JsonIgnore]
        public virtual ICollection<UPFavorite> UPFavorites { get; set; }
        [JsonIgnore]
        public virtual ICollection<UserCartItem> UserCartItems { get; set; }
        [JsonIgnore]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        [JsonIgnore]
        public virtual ICollection<PackageDetail> PackageDetails { get; set; }
    }
}