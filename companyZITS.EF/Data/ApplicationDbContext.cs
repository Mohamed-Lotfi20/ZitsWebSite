using companyZITS.Core.CSModels;
using companyZITS.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace companyZITS.EF.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        #region Db Sets
        public virtual DbSet<Menu> Menus { get; set; }
        public virtual DbSet<OrdersDeliveryLog> OrdersDeliveryLogs { get; set; }
        public virtual DbSet<Contacts> Contacts { get; set; }
        public virtual DbSet<Article> Articles { get; set; }
        public virtual DbSet<ArticlePhoto> ArticlePhotos { get; set; }
        public virtual DbSet<ArticleFavorite> ArticleFavorites { get; set; }
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<ContactUs> ContactUs { get; set; }
        public virtual DbSet<HomeSetting> HomeSettings { get; set; }
        public virtual DbSet<HWWSection> HWWSections { get; set; }
        public virtual DbSet<OurProgram> OurPrograms { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<UPFavorite> UPFavorites { get; set; }
        public virtual DbSet<ProductImage> ProductImages { get; set; }
        public virtual DbSet<ProductStatus> ProductStatus { get; set; }
        public virtual DbSet<ProgramActivitie> ProgramActivities { get; set; }
        public virtual DbSet<ProgramFeature> ProgramFeatures { get; set; }
        public virtual DbSet<ProgramPhoto> ProgramPhotos { get; set; }
        public virtual DbSet<ProductRating> ProductRatings { get; set; }
        public virtual DbSet<Review> Reviews { get; set; }
        public virtual DbSet<UserCartItem> UserCartItems { get; set; }
        public virtual DbSet<UserDevice> UserDevices { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserType> UserTypes { get; set; }
        public virtual DbSet<UserAddress> UsersAddress { get; set; }
        public virtual DbSet<City> Cities { get; set; }
        public virtual DbSet<Government> Governments { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<OrderStatu> OrderStatus { get; set; }
        public virtual DbSet<PaymentStatu> PaymentStatus { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }
        public virtual DbSet<UserPerm> UserPerms { get; set; }
        public virtual DbSet<DemoRequest> DemoRequests { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<WorkingHour> WorkingHours { get; set; }
        public virtual DbSet<OurTeam> OurTeams { get; set; }
        public virtual DbSet<EMRate> EMRates { get; set; }
        public virtual DbSet<Notification> Notifications { get; set; }
        public virtual DbSet<OtpRequest> OtpRequests { get; set; }
        public virtual DbSet<OrderCondition> OrderConditions { get; set; }
        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<UsersLocation> UsersLocations { get; set; }
        public virtual DbSet<LandSectionPhoto> LandSectionPhotos { get; set; }
        public virtual DbSet<Package> Packages { get; set; }
        public virtual DbSet<PackageDetail> PackageDetails { get; set; }
        public virtual DbSet<PhoneVerification> PhoneVerifications { get; set; }
        public virtual DbSet<SubscriptionRequest> SubscriptionRequests { get; set; }
        public virtual DbSet<PricingPlan> PricingPlans { get; set; }
        public virtual DbSet<CurrentServices> CurrentServices { get; set; }
        public virtual DbSet<OrderType> OrderTypes { get; set; }
        public virtual DbSet<SystemImages> SystemImages { get; set; }
        #endregion

        #region DB Querirs
        public DbSet<UsersView> UsersView { get; set; }
        public DbSet<ArticleView> ArticleView { get; set; }
        public DbSet<ArticleFavoritesView> ArticleFavoritesView { get; set; }
        public DbSet<ArticlePhotosView> ArticlePhotosView { get; set; }
        public DbSet<ContactUsView> ContactUsView { get; set; }
        public DbSet<UPFavoritesView> UPFavoritesView { get; set; }
        public DbSet<ProductImagesView> ProductImagesView { get; set; }
        public DbSet<ProductsView> ProductsView { get; set; }
        public DbSet<ProgramActivitiesView> ProgramActivitiesView { get; set; }
        public DbSet<ProgramFeaturesView> ProgramFeaturesView { get; set; }
        public DbSet<ProgramPhotosView> ProgramPhotosView { get; set; }
        public DbSet<UserCartItemsView> UserCartItemsView { get; set; }
        public DbSet<BrandsView> BrandsView { get; set; }
        public DbSet<OurProgramsView> OurProgramsView { get; set; }
        public DbSet<ProductRatingsView> ProductRatingsView { get; set; }
        public DbSet<UsersAddressView> UsersAddressView { get; set; }
        public DbSet<CategoriesView> CategoriesView { get; set; }
        public DbSet<HWWSectionsView> HWWSectionsView { get; set; }
        public DbSet<OrdersView> OrdersView { get; set; }
        public DbSet<PaymentsView> PaymentsView { get; set; }
        public DbSet<OrderDetailsView> OrderDetailsView { get; set; }
        public DbSet<UserPermsView> UserPermsView { get; set; }
        public DbSet<ProfileView> ProfileView { get; set; }
        public DbSet<DemoRequestsView> DemoRequestsView { get; set; }
        public DbSet<ClientsView> ClientsView { get; set; }
        public DbSet<ReviewsView> ReviewsView { get; set; }
        public DbSet<WorkingHoursView> WorkingHoursView { get; set; }
        public DbSet<OurTeamsView> OurTeamsView { get; set; }
        public DbSet<NotificationsView> NotificationsView { get; set; }
        public DbSet<EMRatesView> EMRatesView { get; set; }
        public DbSet<LandSectionPhotoView> LandSectionPhotoView { get; set; }
        public DbSet<ReportView> ReportView { get; set; }
        public DbSet<CurrentServicesView> CurrentServicesView { get; set; }
        public DbSet<PackagesView> PackagesView { get; set; }
        public DbSet<PackageDetailView> PackageDetailView { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

          

            //PK_ArticlePhotos
            builder.Entity<ArticlePhoto>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_ArticlePhotos");

                entity.HasOne(d => d.Article).WithMany(p => p.ArticlePhotos)
                 .HasForeignKey(d => d.ArticleId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ArticlePhotos_Articles");

                entity.HasOne(d => d.User).WithMany(p => p.ArticlePhotos)
               .HasForeignKey(d => d.InsertedUserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ArticlePhotos_Users");


            });

            //PK_AtricleFavorites
            builder.Entity<ArticleFavorite>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_AtricleFavorites");

                entity.HasOne(d => d.Article).WithMany(p => p.ArticleFavorites)
                 .HasForeignKey(d => d.ArticleId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ArticleFavorites_Articles");

                entity.HasOne(d => d.User).WithMany(p => p.ArticleFavorites)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ArticleFavorites_Users");

            });

            //PK_Articles
            builder.Entity<Article>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Articles");

                entity.HasOne(d => d.User).WithMany(p => p.Articles)
                 .HasForeignKey(d => d.InsertedUserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_Articles_Users]");
            });

            //PK_Brands
            builder.Entity<Brand>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Brands");

                entity.HasOne(d => d.User).WithMany(p => p.Brands)
               .HasForeignKey(d => d.InsertedUserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Brands_Users");



            });

            //PK_ContactUs
            builder.Entity<ContactUs>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_ContactUs");

                entity.HasOne(d => d.User).WithMany(p => p.ContactUs)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ContactUs_Users");
            });

            //PK_HomeSettings
            builder.Entity<HomeSetting>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_HomeSettings");

                entity.HasOne(d => d.User).WithMany(p => p.HomeSettings)
               .HasForeignKey(d => d.InsertedUserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_HomeSettings_Users");



            });

            //PK_HWWSections
            builder.Entity<HWWSection>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("[PK_HWWSections]");

                entity.HasOne(d => d.User).WithMany(p => p.HWWSections)
               .HasForeignKey(d => d.InsertedUserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_HWWSections_Users]");



            });


            //[PK_OurPrograms]
            builder.Entity<OurProgram>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("[PK_OurPrograms]");

                entity.HasOne(d => d.User).WithMany(p => p.OurPrograms)
               .HasForeignKey(d => d.InsertedUserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_OurPrograms_Users]");



            });
           

            //PK_ProductImages
            builder.Entity<ProductImage>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_ProductImages");

                entity.HasOne(d => d.Product).WithMany(p => p.ProductImages)
                 .HasForeignKey(d => d.ProductId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ProductImages_Products");

                entity.HasOne(d => d.User).WithMany(p => p.ProductImages)
               .HasForeignKey(d => d.InsertedUserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_ProductImages_Users]");


            });

            //PK_ProductRatings
            builder.Entity<ProductRating>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("[PK_ProductRatings]");

                entity.HasOne(d => d.User).WithMany(p => p.ProductRatings)
               .HasForeignKey(d => d.UserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_ProductRatings_Products]");


                entity.HasOne(d => d.Product).WithMany(p => p.ProductRatings)
               .HasForeignKey(d => d.ProductId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_ProductRatings_Users]");

            });

            //PK_Products
            builder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Products");

                entity.HasOne(d => d.Brand).WithMany(p => p.Products)
                 .HasForeignKey(d => d.BrandId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Products_Brands");

                entity.HasOne(d => d.Category).WithMany(p => p.Products)
                 .HasForeignKey(d => d.CategoryId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Products_Categories");

                entity.HasOne(d => d.ProductStatus).WithMany(p => p.Products)
                 .HasForeignKey(d => d.StatusId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Products_ProductStatus");

                entity.HasOne(d => d.User).WithMany(p => p.Products)
             .HasForeignKey(d => d.InsertedUserId)
             .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_Products_Users]");

            });

            //PK_ProgramActivities
            builder.Entity<ProgramActivitie>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_ProgramActivities");

                entity.HasOne(d => d.OurProgram).WithMany(p => p.ProgramActivities)
                 .HasForeignKey(d => d.ProgramId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ProgramActivities_OurPrograms");

                entity.HasOne(d => d.User).WithMany(p => p.ProgramActivities)
          .HasForeignKey(d => d.InsertedUserId)
          .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ProgramActivities_Users");


            });

            //PK_ProgramFeatures
            builder.Entity<ProgramFeature>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_ProgramFeatures");

                entity.HasOne(d => d.OurProgram).WithMany(p => p.ProgramFeatures)
                 .HasForeignKey(d => d.ProgramId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ProgramFeatures_OurPrograms");

                entity.HasOne(d => d.User).WithMany(p => p.ProgramFeatures)
                  .HasForeignKey(d => d.InsertedUserId)
                  .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ProgramFeatures_Users");

            });

            //PK_ProgramPhotos
            builder.Entity<ProgramPhoto>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_ProgramPhotos");

                entity.HasOne(d => d.OurProgram).WithMany(p => p.ProgramPhotos)
                 .HasForeignKey(d => d.ProgramId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ProgramPhotos_OurPrograms");


                entity.HasOne(d => d.User).WithMany(p => p.ProgramPhotos)
                  .HasForeignKey(d => d.InsertedUserId)
                  .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_ProgramPhotos_Users");




            });

            //PK_Categories
            builder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Categories");

                entity.HasOne(d => d.User).WithMany(p => p.Categories)
               .HasForeignKey(d => d.InsertedUserId)
               .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Categories_Users");



            });

            //PK_UserCartItem
            builder.Entity<UserCartItem>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_CartItems");

                entity.HasOne(d => d.User).WithMany(p => p.UserCartItems)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_CartItems_Users");

                entity.HasOne(d => d.Product).WithMany(p => p.UserCartItems)
                 .HasForeignKey(d => d.ProductId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_CartItems_Products");
            });

            //PK_FavoriteProducts
            builder.Entity<UPFavorite>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_FavoriteProducts");

                entity.HasOne(d => d.Product).WithMany(p => p.UPFavorites)
                 .HasForeignKey(d => d.ProductId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_UPFavorites_Products");

                entity.HasOne(d => d.User).WithMany(p => p.UPFavorites)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_UPFavorites_Users");

            });

            //PK_Users
            builder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Users");

                entity.HasOne(d => d.UserType).WithMany(p => p.Users)
                 .HasForeignKey(d => d.UserTypeId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Users_UserTypes");

            });

            //PK_UsersAddress
            builder.Entity<UserAddress>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_UsersAddress");

                entity.HasOne(d => d.User).WithMany(p => p.UsersAddresses)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_UsersAddress_Users");

                entity.HasOne(d => d.City).WithMany(p => p.UsersAddress)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_UsersAddress_Cities");

                entity.HasOne(d => d.Government).WithMany(p => p.UsersAddress)
                 .HasForeignKey(d => d.GovernmentId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_UsersAddress_Governments");
            });

            //PK_OrderDetails
            builder.Entity<OrderDetail>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_OrderDetails");

                entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails)
                 .HasForeignKey(d => d.OrderId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_OrderDetails_Orders");

                entity.HasOne(d => d.Product).WithMany(p => p.OrderDetails)
                 .HasForeignKey(d => d.ProductId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_OrderDetails_Products");

            });

            //PK_Orders
            builder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Orders");

                entity.HasOne(d => d.OrderStatu).WithMany(p => p.Orders)
                 .HasForeignKey(d => d.OrderStutusId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Orders_OrderStatus");

                entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("[FK_Orders_Users]");

                entity.HasOne(d => d.City).WithMany(p => p.Orders)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Orders_Cities");

                entity.HasOne(d => d.Government).WithMany(p => p.Orders)
                 .HasForeignKey(d => d.GovernmentId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Orders_Governments");
            });

            //PK_Payments
            builder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Payments");

                entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                 .HasForeignKey(d => d.OrderId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Payments_Orders");

                entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Payments)
                 .HasForeignKey(d => d.PaymentMethodId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Payments_PaymentMethods");

            });

            //PK_Cities
            builder.Entity<City>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_UsersAddress");

                entity.HasOne(d => d.Government).WithMany(p => p.Cities)
                 .HasForeignKey(d => d.GovernmentId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_Cities_Governments");
            });

            //DeviceTokens
            builder.Entity<UserDevice>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_DeviceTokens");

                entity.HasOne(d => d.User).WithMany(p => p.UserDevices)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_DeviceTokens_Users");
            });

            //UsersLocations
            builder.Entity<UsersLocation>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_UsersLocations");

                entity.HasOne(d => d.User).WithMany(p => p.UsersLocations)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_UsersLocations_Users");

            });

            builder.Entity<PhoneVerification>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_PhoneVerifications");

                entity.HasOne(d => d.User).WithMany(p => p.PhoneVerifications)
                 .HasForeignKey(d => d.UserId)
                 .OnDelete(DeleteBehavior.NoAction).HasConstraintName("FK_PhoneVerifications_Users");


            });
        }
    
    
    }
}

namespace companySystem.EF.Data
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        #region Db Sets
        public virtual DbSet<Bill> Bills { get; set; }
        public virtual DbSet<TSTicket> TSTickets { get; set; }
        public virtual DbSet<TSSubscription> TSSubscriptions { get; set; }
        public virtual DbSet<CusomersDevice> CusomersDevices { get; set; }
        public virtual DbSet<TSRequest> TSRequests { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<program> programs { get; set; }
        #endregion

        #region DB Querirs
        public DbSet<TSTicketsView> TSTicketsView { get; set; }
        public DbSet<TSSubscriptionsView> TSSubscriptionsView { get; set; }
        public DbSet<View_Bills> View_Bills { get; set; }
        public DbSet<View_OrdersBills> View_OrdersBills { get; set; }
        public DbSet<View_BillDetails> View_BillDetails { get; set; }



        #endregion
    }
}
