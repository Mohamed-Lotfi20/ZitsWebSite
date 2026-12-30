using companyZITS.Core.Models;
using companyZITS.Core.CSModels;
using companyZITS.Core.Repositories;
using companySystem.Core.Repositories;
using companyZITS.Core;
using companyZITS.EF.Data;
using companySystem.EF.Data;
using companyZITS.EF.Repositories;
using companySystem.EF.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;

namespace companyZITS.EF
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _currentTransaction;

        #region Models
        public IBaseRepository<Menu> Menus { get; set; }
        public IBaseRepository<OrdersDeliveryLog> OrdersDeliveryLogs { get; set; }
        public IBaseRepository<Contacts> Contacts { get; set; }
        public IBaseRepository<Client> Clients { get; set; }
        public IBaseRepository<EMRate> EMRates { get; set; }
        public IBaseRepository<Bill> Bills { get; set; }
        public IBaseRepository<TSTicket> TSTickets { get; set; }
        public IBaseRepository<TSSubscription> TSSubscriptions { get; set; }
        public IBaseRepository<CusomersDevice> CusomersDevices { get; set; }
        public IBaseRepository<TSRequest> TSRequests { get; set; }
        public IBaseRepository<UserDevice> UserDevices { get; set; }
        public IBaseRepository<Notification> Notifications { get; set; }
        public IBaseRepository<OtpRequest> OtpRequests { get; set; }
        public IBaseRepository<Country> Countries { get; set; }
        public IBaseRepository<OrderCondition> OrderConditions { get; set; }
        public IBaseRepository<UsersLocation> UsersLocations { get; set; }
        public IBaseRepository<LandSectionPhoto> LandSectionPhotos { get; set; }
        public IBaseRepository<PhoneVerification> PhoneVerifications { get; set; }
        public IBaseRepository<SubscriptionRequest> SubscriptionRequests { get; set; }
        public IBaseRepository<PricingPlan> PricingPlans { get; set; }
        public IBaseRepository<Article> Articles { get; set; }
        public IBaseRepository<ArticlePhoto> ArticlePhotos { get; set; }
        public IBaseRepository<ArticleFavorite> ArticleFavorites { get; set; }
        public IBaseRepository<Brand> Brands { get; set; }
        public IBaseRepository<ContactUs> ContactUs { get; set; }
        public IBaseRepository<HomeSetting> HomeSettings { get; set; }
        public IBaseRepository<HWWSection> HWWSections { get; set; }
        public IBaseRepository<OurProgram> OurPrograms { get; set; }
        public IBaseRepository<Product> Products { get; set; }
        public IBaseRepository<Category> Categories { get; set; }
        public IBaseRepository<UPFavorite> UPFavorites { get; set; }
        public IBaseRepository<ProductImage> ProductImages { get; set; }
        public IBaseRepository<ProductStatus> ProductStatus { get; set; }
        public IBaseRepository<ProgramActivitie> ProgramActivities { get; set; }
        public IBaseRepository<ProgramFeature> ProgramFeatures { get; set; }
        public IBaseRepository<ProgramPhoto> ProgramPhotos { get; set; }
        public IBaseRepository<ProductRating> ProductRatings { get; set; }
        public IBaseRepository<Review> Reviews { get; set; }
        public IBaseRepository<User> Users { get; set; }
        public IBaseRepository<UserAddress> UsersAddress { get; set; }
        public IBaseRepository<UserCartItem> UserCartItems { get; set; }
        public IBaseRepository<UserDevice> UserDevice { get; set; }
        public IBaseRepository<UsersView> UsersView { get; set; }
        public IBaseRepository<UserType> UserTypes { get; set; }
        public IBaseRepository<City> Cities { get; set; }
        public IBaseRepository<Government> Governments { get; set; }
        public IBaseRepository<Order> Orders { get; set; }
        public IBaseRepository<OrderDetail> OrderDetails { get; set; }
        public IBaseRepository<OrderStatu> OrderStatus { get; set; }
        public IBaseRepository<Payment> Payments { get; set; }
        public IBaseRepository<PaymentMethod> PaymentMethods { get; set; }
        public IBaseRepository<PaymentStatu> PaymentStatus { get; set; }
        public IBaseRepository<UserPerm> UserPerms { get; set; }
        public IBaseRepository<DemoRequest> DemoRequests { get; set; } 
        public IBaseRepository<OrderType> OrderTypes { get; set; }        
        public IBaseRepository<SystemImages> SystemImages { get; set; }
        #endregion

        #region View
        public IBaseRepository<ArticleView> ArticleView { get; set; }
        public IBaseRepository<ArticleFavoritesView> ArticleFavoritesView { get; set; }
        public IBaseRepository<ArticlePhotosView> ArticlePhotosView { get; set; }
        public IBaseRepository<ContactUsView> ContactUsView { get; set; }
        public IBaseRepository<UPFavoritesView> UPFavoritesView { get; set; }
        public IBaseRepository<ProductImagesView> ProductImagesView { get; set; }
        public IBaseRepository<ProductsView> ProductsView { get; set; }
        public IBaseRepository<ProgramActivitiesView> ProgramActivitiesView { get; set; }
        public IBaseRepository<ProgramPhotosView> ProgramPhotosView { get; set; }
        public IBaseRepository<ProgramFeaturesView> ProgramFeaturesView { get; set; }
        public IBaseRepository<UserCartItemsView> UserCartItemsView { get; set; }
        public IBaseRepository<BrandsView> BrandsView { get; set; }
        public IBaseRepository<OurProgramsView> OurProgramsView { get; set; }
        public IBaseRepository<ProductRatingsView> ProductRatingsView { get; set; }
        public IBaseRepository<UsersAddressView> UsersAddressView { get; set; }
        public IBaseRepository<CategoriesView> CategoriesView { get; set; }
        public IBaseRepository<HWWSectionsView> HWWSectionsView { get; set; }
        public IBaseRepository<OrdersView> OrdersView { get; set; }
        public IBaseRepository<PaymentsView> PaymentsView { get; set; }
        public IBaseRepository<OrderDetailsView> OrderDetailsView { get; set; }
        public IBaseRepository<UserPermsView> UserPermsView { get; set; }
        public IBaseRepository<ProfileView> ProfileView { get; set; }
        public IBaseRepository<DemoRequestsView> DemoRequestsView { get; set; }
        public IBaseRepository<ClientsView> ClientsView { get; set; }
        public IBaseRepository<ReviewsView> ReviewsView { get; set; }
        public IBaseRepository<WorkingHour> WorkingHours { get; set; }
        public IBaseRepository<WorkingHoursView> WorkingHoursView { get; set; }
        public IBaseRepository<OurTeam> OurTeams { get; set; }
        public IBaseRepository<OurTeamsView> OurTeamsView { get; set; }
        public IBaseRepository<NotificationsView> NotificationsView { get; set; }
        public IBaseRepository<EMRatesView> EMRatesView { get; set; }
        public IBaseRepository<LandSectionPhotoView> LandSectionPhotoView { get; set; }
        public IBaseRepository<ReportView> ReportView { get; set; }
        public IBaseRepository<CurrentServices> currentServices { get; set; }
        public IBaseRepository<CurrentServicesView> CurrentServicesView { get; set; }
        public IBaseRepository<Package> Packages { get; set; }
        public IBaseRepository<PackagesView> PackagesView { get; set; }
        public IBaseRepository<PackageDetail> PackageDetails { get; set; }
        public IBaseRepository<PackageDetailView> PackageDetailView { get; set; }
        #endregion
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            Menus = new BaseRepository<Menu>(_context);
            OrdersDeliveryLogs = new BaseRepository<OrdersDeliveryLog>(_context);
            Contacts = new BaseRepository<Contacts>(_context);
            Articles = new BaseRepository<Article>(_context);
            ArticleFavorites = new BaseRepository<ArticleFavorite>(_context);
            ArticlePhotos = new BaseRepository<ArticlePhoto>(_context);
            Brands = new BaseRepository<Brand>(_context);
            ContactUs = new BaseRepository<ContactUs>(_context);
            HomeSettings = new BaseRepository<HomeSetting>(_context);
            HWWSections = new BaseRepository<HWWSection>(_context);
            OurPrograms = new BaseRepository<OurProgram>(_context);
            Categories = new BaseRepository<Category>(_context);
            UPFavorites = new BaseRepository<UPFavorite>(_context);
            Products = new BaseRepository<Product>(_context);
            ProductImages = new BaseRepository<ProductImage>(_context);
            ProductStatus = new BaseRepository<ProductStatus>(_context);
            ProgramActivities = new BaseRepository<ProgramActivitie>(_context);
            ProgramFeatures = new BaseRepository<ProgramFeature>(_context);
            ProgramPhotos = new BaseRepository<ProgramPhoto>(_context);
            ProductRatings = new BaseRepository<ProductRating>(_context);
            Reviews = new BaseRepository<Review>(_context);
            Users = new BaseRepository<User>(_context);
            UsersAddress = new BaseRepository<UserAddress>(_context);
            DemoRequests = new BaseRepository<DemoRequest>(_context);
            Clients = new BaseRepository<Client>(_context);
            Cities = new BaseRepository<City>(_context);
            Governments = new BaseRepository<Government>(_context);
            Payments = new BaseRepository<Payment>(_context);
            PaymentMethods = new BaseRepository<PaymentMethod>(_context);
            PaymentStatus = new BaseRepository<PaymentStatu>(_context);
            Orders = new BaseRepository<Order>(_context);
            OrderDetails = new BaseRepository<OrderDetail>(_context);
            OrderStatus = new BaseRepository<OrderStatu>(_context);
            UserPerms = new BaseRepository<UserPerm>(_context);
            UserCartItems = new BaseRepository<UserCartItem>(_context);
            UserDevice = new BaseRepository<UserDevice>(_context);
            UsersView = new BaseRepository<UsersView>(_context);
            UserTypes = new BaseRepository<UserType>(_context);
            EMRates = new BaseRepository<EMRate>(_context);
            Bills = new BaseRepository<Bill>(_context);
            TSTickets = new BaseRepository<TSTicket>(_context);
            TSSubscriptions = new BaseRepository<TSSubscription>(_context);
            CusomersDevices = new BaseRepository<CusomersDevice>(_context);
            TSRequests = new BaseRepository<TSRequest>(_context);
            UserDevices = new BaseRepository<UserDevice>(_context);
            Notifications = new BaseRepository<Notification>(_context);
            OtpRequests = new BaseRepository<OtpRequest>(_context);
            Countries = new BaseRepository<Country>(_context);
            OrderConditions = new BaseRepository<OrderCondition>(_context);
            UsersLocations = new BaseRepository<UsersLocation>(_context);     
            LandSectionPhotos = new BaseRepository<LandSectionPhoto>(_context);
            currentServices = new BaseRepository<CurrentServices>(_context);
            Packages = new BaseRepository<Package>(_context);
            PackageDetails = new BaseRepository<PackageDetail>(_context);
            PhoneVerifications = new BaseRepository<PhoneVerification>(_context);
            SubscriptionRequests = new BaseRepository<SubscriptionRequest>(_context);
            PricingPlans = new BaseRepository<PricingPlan>(_context);
            OrderTypes = new BaseRepository<OrderType>(_context);
            SystemImages = new BaseRepository<SystemImages>(_context);

            ArticleFavoritesView = new BaseRepository<ArticleFavoritesView>(_context);
            ArticlePhotosView = new BaseRepository<ArticlePhotosView>(_context);
            ArticleView = new BaseRepository<ArticleView>(_context);
            BrandsView = new BaseRepository<BrandsView>(_context);
            ContactUsView = new BaseRepository<ContactUsView>(_context);
            UPFavoritesView = new BaseRepository<UPFavoritesView>(_context);
            ProductImagesView = new BaseRepository<ProductImagesView>(_context);
            ProductsView = new BaseRepository<ProductsView>(_context);
            ProgramActivitiesView = new BaseRepository<ProgramActivitiesView>(_context);
            ProgramPhotosView = new BaseRepository<ProgramPhotosView>(_context);
            UserCartItemsView = new BaseRepository<UserCartItemsView>(_context);
            ProgramFeaturesView = new BaseRepository<ProgramFeaturesView>(_context);
            OurProgramsView = new BaseRepository<OurProgramsView>(_context);
            UsersAddressView = new BaseRepository<UsersAddressView>(_context);
            ProductRatingsView = new BaseRepository<ProductRatingsView>(_context);
            CategoriesView = new BaseRepository<CategoriesView>(_context);
            HWWSectionsView = new BaseRepository<HWWSectionsView>(_context);
            OrdersView = new BaseRepository<OrdersView>(_context);
            PaymentsView = new BaseRepository<PaymentsView>(_context);
            OrderDetailsView = new BaseRepository<OrderDetailsView>(_context);
            UserPermsView = new BaseRepository<UserPermsView>(_context);
            ProfileView = new BaseRepository<ProfileView>(_context);
            DemoRequestsView = new BaseRepository<DemoRequestsView>(_context);
            ClientsView = new BaseRepository<ClientsView>(_context);
            ReviewsView = new BaseRepository<ReviewsView>(_context);
            OurTeams = new BaseRepository<OurTeam>(_context);
            OurTeamsView = new BaseRepository<OurTeamsView>(_context);
            WorkingHours = new BaseRepository<WorkingHour>(_context);
            WorkingHoursView = new BaseRepository<WorkingHoursView>(_context);
            NotificationsView = new BaseRepository<NotificationsView>(_context);
            EMRatesView = new BaseRepository<EMRatesView>(_context);
            LandSectionPhotoView = new BaseRepository<LandSectionPhotoView>(_context);
            ReportView = new BaseRepository<ReportView>(_context);
            CurrentServicesView = new BaseRepository<CurrentServicesView>(_context);
            PackagesView = new BaseRepository<PackagesView>(_context);
            PackageDetailView = new BaseRepository<PackageDetailView>(_context);
        }

        //Transactional Method
        public async Task ExecuteTransactionAsync(Func<Task> action)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                try
                {
                    await action();

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            if (_currentTransaction != null)
                return _currentTransaction;

            _currentTransaction = await _context.Database.BeginTransactionAsync();
            return _currentTransaction;
        }
        public async Task CommitTransactionAsync()
        {
            if (_currentTransaction == null) throw new InvalidOperationException("No transaction to commit.");
            await _currentTransaction.CommitAsync();
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
        public async Task RollbackTransactionAsync()
        {
            if (_currentTransaction == null) return;
            await _currentTransaction.RollbackAsync();
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
        public int Complete()
        {
            return _context.SaveChanges();
        }
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _context.Dispose();
        }
    }
}



namespace companySystem.EF
{
    public class UnitOfWorkSystem: IUnitOfWorkSystem
    {
        private readonly AppDbContext _context;
        public IBaseRepositorySystem<Bill> Bills { get; set; }
        public IBaseRepositorySystem<TSTicket> TSTickets { get; set; }
        public IBaseRepositorySystem<TSSubscription> TSSubscriptions { get; set; }
        public IBaseRepositorySystem<CusomersDevice> CusomersDevices { get; set; }
        public IBaseRepositorySystem<TSRequest> TSRequests { get; set; }
        public IBaseRepositorySystem<Customer> Customers { get; set; }
        public IBaseRepositorySystem<program> programs { get; set; }
        public IBaseRepositorySystem<TSTicketsView> TSTicketsView { get; set; }
        public IBaseRepositorySystem<TSSubscriptionsView> TSSubscriptionsView { get; set; }
        public IBaseRepositorySystem<View_Bills> View_Bills { get; set; }
        public IBaseRepositorySystem<View_OrdersBills> View_OrdersBills { get; set; }
        public IBaseRepositorySystem<View_BillDetails> View_BillDetails { get; set; }

        public UnitOfWorkSystem(AppDbContext context)
        {
            _context = context;
            Bills = new BaseRepositorySystem<Bill>(_context);
            TSTickets = new BaseRepositorySystem<TSTicket>(_context);
            TSSubscriptions = new BaseRepositorySystem<TSSubscription>(_context);
            CusomersDevices = new BaseRepositorySystem<CusomersDevice>(_context);
            TSRequests = new BaseRepositorySystem<TSRequest>(_context);
            Customers = new BaseRepositorySystem<Customer>(_context);
            programs = new BaseRepositorySystem<program>(_context);
            TSTicketsView = new BaseRepositorySystem<TSTicketsView>(_context);
            TSSubscriptionsView = new BaseRepositorySystem<TSSubscriptionsView>(_context);
            View_Bills = new BaseRepositorySystem<View_Bills>(_context);
            View_OrdersBills = new BaseRepositorySystem<View_OrdersBills>(_context);
            View_BillDetails = new BaseRepositorySystem<View_BillDetails>(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

