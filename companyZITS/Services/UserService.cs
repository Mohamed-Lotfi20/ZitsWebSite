using companyZITS.Core;
using companyZITS.Core.Models;
using companyZITS.Api.IServices;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using companyZITS.EF.Helpers;
using companyZITS.Core.Helpers;

namespace companyZITS.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _userId;
        private readonly int _userTypeId;

        public UserService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;

            var user = _httpContextAccessor.HttpContext?.User;
            _userId = int.Parse(user?.FindFirst("uid")?.Value ?? "0");
            _userTypeId = int.Parse(user?.FindFirst("userTypeId")?.Value ?? "0");
        }

        public int GetUserId()
        {
            return _userId;
        }

        public int GetUserTypeId()
        {
            return _userTypeId;
        }

        public async Task GetUserLocation(double? lat, double? lon)
        {
            if (lat == null || lon == null) return;
            if (_userId != 0)
            {
                var existingUserLocation = await _unitOfWork.UsersLocations.FindAsync(u => u.UserId == _userId);
                if (existingUserLocation != null)
                {
                    if (lat != 0 || lon != 0)
                    {
                        existingUserLocation.Latitude = (decimal)lat;
                        existingUserLocation.Longitude = (decimal)lon;
                        existingUserLocation.LastUpdated = DateTime.UtcNow;

                        _unitOfWork.UsersLocations.Update(existingUserLocation);
                        await _unitOfWork.CompleteAsync();
                    }
                }
                else
                {
                    var usersLocation = new UsersLocation
                    {
                        UserId = _userId,
                        Latitude = (decimal)lat,
                        Longitude = (decimal)lon,
                        LastUpdated = DateTime.UtcNow.GetLocalDateTime(),
                    };

                    await _unitOfWork.UsersLocations.AddAsync(usersLocation);
                    await _unitOfWork.CompleteAsync();
                }
            }
        }

    }
}
