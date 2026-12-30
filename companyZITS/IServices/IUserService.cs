namespace companyZITS.Api.IServices
{
    public interface IUserService
    {
        public int GetUserId();
        public int GetUserTypeId();
        public Task GetUserLocation(double? lat, double? lon);
    }
}
