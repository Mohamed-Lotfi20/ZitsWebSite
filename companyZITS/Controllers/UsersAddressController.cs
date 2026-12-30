using companyZITS.Api.Dtos;
using companyZITS.Core;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using companyZITS.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{
    [Authorize]


    [Route("api/[controller]")]
    [ApiController]
    public class UsersAddressController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<UsersAddressController> _localizer;
        public UsersAddressController(IStringLocalizer<UsersAddressController> localizer, IUnitOfWork unitOfWork)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
        }
        private int GetUserTypeId()
        {
            return int.Parse(User.FindFirst("userTypeId")?.Value ?? "0");
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }

        [HttpGet]
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.UsersAddressSM sm)
        {
            try
            {
                int userTypeId = int.Parse(User.FindFirst(type: "userTypeId").Value);

                if (userTypeId != 2)
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });

                }
                Expression<Func<UsersAddressView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue) ||
                                                     c.FullName.Contains(filterParams.SearchValue) ||
                                                     c.GovenmentName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.GovenmentName_En.Contains(filterParams.SearchValue)||
                                                     c.CityName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.CityName_En.Contains(filterParams.SearchValue)
                                     )
                                                     && (sm == null || sm.Id == null || c.Id == sm.Id)
                                                     && (sm == null || sm.UserId == null || c.UserId == sm.UserId)
                                   
                                                   );


                var _list = _unitOfWork.UsersAddressView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<UsersAddressView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, list.TotalPages });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            };
        }
 
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var lst = _unitOfWork.UsersAddressView.GetAll()
                          .Where(c => c.Id == id)
                          .ToList();
                if (lst != null)
                {
                    return Ok(new { result = lst, totalCount = await _unitOfWork.UsersAddressView.CountAsync() });
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }
       
        [HttpGet("GetByUserId")]
        public async Task<IActionResult> GetByUserId()
        {
            int userId = GetUserId();

            try
            {
                var UserAddresses = await _unitOfWork.UsersAddressView.FindAllAsync(c => c.UserId == userId);
                if (UserAddresses != null)
                {
                    return Ok(new { result = UserAddresses, totalCount = UserAddresses.Count() });
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UsersAddressDTO dto)
        {

            try
            {
                int userId = GetUserId();
                var UserAddress = new UserAddress
                {
                    UserId = userId,
                    GovernmentId = dto.GovernmentId,    
                    CityId=dto.CityId,  
                    Address = dto.Address,
                };

                await _unitOfWork.UsersAddress.AddAsync(UserAddress);


                _unitOfWork.Complete();

                return Ok(UserAddress);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                int userId = GetUserId();

                var _UsersAddress = _unitOfWork.UsersAddress.Find(c => c.Id == id && c.UserId == userId);
                if (_UsersAddress == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
                }

                _UsersAddress.IsDeleted = true;
                _unitOfWork.UsersAddress.Update(_UsersAddress);          
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
    }
}
