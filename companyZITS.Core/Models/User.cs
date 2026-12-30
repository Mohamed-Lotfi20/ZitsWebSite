
namespace companyZITS.Core.Models
{
    using companyZITS.Core.Models;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.Contracts;
    using System.Text.Json.Serialization;

    public partial class User
    {

        public User()
        {
            this.Articles = new HashSet<Article>();
            this.ArticleFavorites = new HashSet<ArticleFavorite>();
            this.ArticlePhotos = new HashSet<ArticlePhoto>();
            this.Brands = new HashSet<Brand>();
            this.ContactUs = new HashSet<ContactUs>();
            this.HomeSettings = new HashSet<HomeSetting>();
            this.HWWSections = new HashSet<HWWSection>();
            this.Orders = new HashSet<Order>();
            this.OurPrograms = new HashSet<OurProgram>();
            this.ProductImages = new HashSet<ProductImage>();
            this.ProductRatings = new HashSet<ProductRating>();
            this.Products = new HashSet<Product>();
            this.ProgramActivities = new HashSet<ProgramActivitie>();
            this.ProgramFeatures = new HashSet<ProgramFeature>();
            this.ProgramPhotos = new HashSet<ProgramPhoto>();
            this.Categories = new HashSet<Category>();
            this.UPFavorites = new HashSet<UPFavorite>();
            this.UserCartItems = new HashSet<UserCartItem>();
            this.UserPerms = new HashSet<UserPerm>();
            this.EMRates = new HashSet<EMRate>();
            this.UserDevices = new HashSet<UserDevice>();
            this.Notifications = new HashSet<Notification>();
            this.UsersAddresses = new HashSet<UserAddress>();
            this.UsersLocations = new HashSet<UsersLocation>();
            this.PhoneVerifications = new HashSet<PhoneVerification>();
        }
        public int Id { get; set; }
        public int UserTypeId { get; set; }
        public string FullName { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? Mobile { get; set; }
        public string? Mobile2 { get; set; }
        public string Password { get; set; }
        public string? DefaultLang { get; set; }
        public string? RefreshToken { get; set; }
        public Nullable<System.DateTime> RefreshTokenExpiryTime { get; set; }
        public DateTime? InsertDate { get; set; }
        public string? PhotoURL { get; set; }
        public string? PhotoTitle { get; set; }
        public string? PhotoDiscription { get; set; }
        public Nullable<bool> IsAdmin { get; set; }
        public Nullable<bool> IsInTop { get; set; }
        public Nullable<int> RelatedClientId { get; set; }
        public Nullable<int> InsertedUserId { get; set; }
        public Nullable<int> LastModifiedUserId { get; set; }
        public Nullable<System.DateTime> LastModifiedDate { get; set; }
        public Nullable<bool> IsNotifyforWattsApp { get; set; }
        public Nullable<bool> IsDeleted { get; set; }
        public Nullable<bool> BusinessOwner { get; set; }
        public string? KeySystem { get; set; }

        [JsonIgnore]
        public virtual ICollection<EMRate> EMRates { get; set; }
        [JsonIgnore]
        public virtual ICollection<Article> Articles { get; set; }
        [JsonIgnore]
        public virtual ICollection<ArticleFavorite> ArticleFavorites { get; set; }
        [JsonIgnore]
        public virtual ICollection<ArticlePhoto> ArticlePhotos { get; set; }
        [JsonIgnore]
        public virtual ICollection<Brand> Brands { get; set; }
        [JsonIgnore]
        public virtual ICollection<ContactUs> ContactUs { get; set; }
        [JsonIgnore]
        public virtual ICollection<HomeSetting> HomeSettings { get; set; }
        [JsonIgnore]
        public virtual ICollection<HWWSection> HWWSections { get; set; }
        [JsonIgnore]
        public virtual ICollection<OurProgram> OurPrograms { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProductImage> ProductImages { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProductRating> ProductRatings { get; set; }
        [JsonIgnore]
        public virtual ICollection<Product> Products { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProgramActivitie> ProgramActivities { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProgramFeature> ProgramFeatures { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProgramPhoto> ProgramPhotos { get; set; }
        [JsonIgnore]
        public virtual ICollection<Category> Categories { get; set; }
        [JsonIgnore]
        public virtual ICollection<UPFavorite> UPFavorites { get; set; }
        [JsonIgnore]
        public virtual ICollection<UserCartItem> UserCartItems { get; set; }
        [JsonIgnore]
        public virtual UserType UserType { get; set; }
        [JsonIgnore]
        public virtual ICollection<UserAddress> UsersAddresses { get; set; }
        [JsonIgnore]
        public virtual ICollection<Order> Orders { get; set; }
        [JsonIgnore]
        public virtual ICollection<UserPerm> UserPerms { get; set; }

        [JsonIgnore]
        public virtual ICollection<UserDevice> UserDevices { get; set; }
        [JsonIgnore]
        public virtual ICollection<Notification> Notifications { get; set; }
        [JsonIgnore]
        public virtual ICollection<UsersLocation> UsersLocations { get; set; }
        [JsonIgnore]
        public virtual ICollection<PhoneVerification> PhoneVerifications { get; set; }
    }
}
