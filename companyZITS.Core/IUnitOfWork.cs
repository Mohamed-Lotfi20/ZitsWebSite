using companySystem.Core.Repositories;
using companyZITS.Core.CSModels;
using companyZITS.Core.Models;
using companyZITS.Core.Repositories;
using companyZITS.Core.ViewModels;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections.Generic;

namespace companyZITS.Core
{
    public interface IUnitOfWork: IDisposable
    {
        IBaseRepository<Menu> Menus { get; set; }
        IBaseRepository<OrdersDeliveryLog> OrdersDeliveryLogs { get; set; }
        IBaseRepository<Contacts> Contacts { get; set; }
        IBaseRepository<Article> Articles { get; set; }
        IBaseRepository<ArticlePhoto> ArticlePhotos { get; set; }
        IBaseRepository<ArticleFavorite> ArticleFavorites { get; set; }
        IBaseRepository<Brand> Brands { get; set; }
        IBaseRepository<ContactUs> ContactUs { get; set; }
        IBaseRepository<HomeSetting> HomeSettings { get; set; }
        IBaseRepository<HWWSection> HWWSections { get; set; }
        IBaseRepository<OurProgram> OurPrograms { get; set; }
        IBaseRepository<Product> Products { get; set; }
        IBaseRepository<Category> Categories { get; set; }
        IBaseRepository<UPFavorite> UPFavorites { get; set; }
        IBaseRepository<ProductImage> ProductImages { get; set; }
        IBaseRepository<ProductStatus> ProductStatus { get; set; }
        IBaseRepository<ProgramActivitie> ProgramActivities { get; set; }
        IBaseRepository<ProgramFeature> ProgramFeatures { get; set; }
        IBaseRepository<ProgramPhoto> ProgramPhotos { get; set; }
        IBaseRepository<ProductRating> ProductRatings { get; set; }
        IBaseRepository<City> Cities { get; set; }
        IBaseRepository<Government> Governments { get; set; }
        IBaseRepository<Payment> Payments { get; set; }
        IBaseRepository<PaymentMethod> PaymentMethods { get; set; }
        IBaseRepository<PaymentStatu> PaymentStatus { get; set; }
        IBaseRepository<Order> Orders { get; set; }
        IBaseRepository<OrderDetail> OrderDetails { get; set; }
        IBaseRepository<OrderStatu> OrderStatus { get; set; }
        IBaseRepository<UserPerm> UserPerms { get; set; }
        IBaseRepository<Review> Reviews { get; set; }
        IBaseRepository<User> Users { get; set; }
        IBaseRepository<UserAddress> UsersAddress { get; set; }
        IBaseRepository<UserCartItem> UserCartItems { get; set; }
        IBaseRepository<UserDevice> UserDevice { get; set; }
        IBaseRepository<UsersView> UsersView { get; set; }
        IBaseRepository<UserType> UserTypes { get; set; }
        IBaseRepository<EMRate> EMRates { get; set; }
        IBaseRepository<UserDevice> UserDevices { get; set; }
        IBaseRepository<Notification> Notifications { get; set; }
        IBaseRepository<OtpRequest> OtpRequests { get; set; }
        IBaseRepository<OrderCondition> OrderConditions { get; set; }
        IBaseRepository<Country> Countries { get; set; }
        IBaseRepository<UsersLocation> UsersLocations { get; set; }
        IBaseRepository<LandSectionPhoto> LandSectionPhotos { get; set; }
        IBaseRepository<CurrentServices> currentServices { get; set; }
        IBaseRepository<Package> Packages { get; set; }
        IBaseRepository<PackageDetail> PackageDetails { get; set; }
        IBaseRepository<PhoneVerification> PhoneVerifications { get; set; }
        IBaseRepository<SubscriptionRequest> SubscriptionRequests { get; set; }
        IBaseRepository<PricingPlan> PricingPlans { get; set; }
        IBaseRepository<OrderType> OrderTypes { get; set; }
        IBaseRepository<SystemImages> SystemImages { get; set; }
        IBaseRepository<ArticleView> ArticleView { get; set; }
        IBaseRepository<ArticleFavoritesView> ArticleFavoritesView { get; set; }
        IBaseRepository<ArticlePhotosView> ArticlePhotosView { get; set; }
        IBaseRepository<ContactUsView> ContactUsView { get; set; }
        IBaseRepository<UPFavoritesView> UPFavoritesView { get; set; }
        IBaseRepository<ProductImagesView> ProductImagesView { get; set; }
        IBaseRepository<ProductsView> ProductsView { get; set; }
        IBaseRepository<ProgramActivitiesView> ProgramActivitiesView { get; set; }
        IBaseRepository<ProgramFeaturesView> ProgramFeaturesView { get; set; }
        IBaseRepository<ProgramPhotosView> ProgramPhotosView { get; set; }
        IBaseRepository<UserCartItemsView> UserCartItemsView { get; set; }
        IBaseRepository<BrandsView> BrandsView { get; set; }
        IBaseRepository<OurProgramsView> OurProgramsView { get; set; }
        IBaseRepository<ProductRatingsView> ProductRatingsView { get; set; }
        IBaseRepository<UsersAddressView> UsersAddressView { get; set; }
        IBaseRepository<CategoriesView> CategoriesView { get; set; }
        IBaseRepository<HWWSectionsView> HWWSectionsView { get; set; }
        IBaseRepository<OrdersView> OrdersView { get; set; }
        IBaseRepository<PaymentsView> PaymentsView { get; set; }
        IBaseRepository<OrderDetailsView> OrderDetailsView { get; set; }
        IBaseRepository<UserPermsView> UserPermsView { get; set; }
        IBaseRepository<ProfileView> ProfileView { get; set; }
        IBaseRepository<DemoRequest> DemoRequests { get; set; }
        IBaseRepository<DemoRequestsView> DemoRequestsView { get; set; }
        IBaseRepository<Client> Clients { get; set; }
        IBaseRepository<ClientsView> ClientsView { get; set; }
        IBaseRepository<ReviewsView> ReviewsView { get; set; }
        IBaseRepository<WorkingHour> WorkingHours { get; set; }
        IBaseRepository<WorkingHoursView> WorkingHoursView { get; set; }
        IBaseRepository<OurTeam> OurTeams { get; set; }
        IBaseRepository<OurTeamsView> OurTeamsView { get; set; }
        IBaseRepository<NotificationsView> NotificationsView { get; set; }
        IBaseRepository<EMRatesView> EMRatesView { get; set; }
        IBaseRepository<LandSectionPhotoView> LandSectionPhotoView { get; set; }
        IBaseRepository<ReportView> ReportView { get; set; }
        IBaseRepository<CurrentServicesView> CurrentServicesView { get; set; }
        IBaseRepository<PackagesView> PackagesView { get; set; }
        IBaseRepository<PackageDetailView> PackageDetailView { get; set; }

        Task ExecuteTransactionAsync(Func<Task> action);
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task RollbackTransactionAsync();
        Task CommitTransactionAsync();
        Task<int> CompleteAsync();
        int Complete();
    };
}

namespace companyZITS.Core
{
    public interface IUnitOfWorkSystem : IDisposable
    {
        IBaseRepositorySystem<Bill> Bills { get; set; }
        IBaseRepositorySystem<TSTicket> TSTickets { get; set; }
        IBaseRepositorySystem<TSSubscription> TSSubscriptions { get; set; }
        IBaseRepositorySystem<CusomersDevice> CusomersDevices { get; set; }
        IBaseRepositorySystem<TSRequest> TSRequests { get; set; }
        IBaseRepositorySystem<Customer> Customers { get; set; }
        IBaseRepositorySystem<program> programs { get; set; }
        IBaseRepositorySystem<TSTicketsView> TSTicketsView {  get; set; }
        IBaseRepositorySystem<TSSubscriptionsView> TSSubscriptionsView { get; set; }
        IBaseRepositorySystem<View_Bills> View_Bills { get; set; }
        IBaseRepositorySystem<View_OrdersBills> View_OrdersBills { get; set; }
        IBaseRepositorySystem<View_BillDetails> View_BillDetails { get; set; }

        int Complete();
        Task<int> CompleteAsync();
    };
}
