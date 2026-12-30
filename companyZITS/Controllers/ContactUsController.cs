using companyZITS.Api.Dtos;
using companyZITS.Core;
using companyZITS.Core.IRepositories;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ContactUsController : ControllerBase
    {
        int MenuId = 17;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;

        private readonly IStringLocalizer<ContactUsController> _localizer;
        public ContactUsController(IStringLocalizer<ContactUsController> localizer, IUnitOfWork unitOfWork,IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _authService = authService;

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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ContactUsSM sm)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userTypeId = GetUserTypeId();
               
                Expression<Func<ContactUsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.Email.Contains(filterParams.SearchValue) ||
                                                     c.Name.Contains(filterParams.SearchValue) ||
                                                     c.FullName.Contains(filterParams.SearchValue) ||
                                                     c.Phone.Contains(filterParams.SearchValue) 
                                                     && (sm == null || sm.UserId == null || c.UserId == sm.UserId))


                                                     )
                                             

                                                   ;

                var _list = _unitOfWork.ContactUsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ContactUsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, list.TotalPages });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
  
                var contact = await _unitOfWork.ContactUsView.FindAsync(c => c.id == id);
                if (contact != null)
                {
                    return Ok(new { result = contact, rank = contact.RowNo, totalCount = await _unitOfWork.ContactUsView.CountAsync() });
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ContactUsDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            try
            {
                var contactUs = new ContactUs
                {
                    UserId = GetUserId(),
                    Phone = dto.Phone,
                    Email = dto.Email,
                    Message = dto.Message,
                    Name = dto.Name,
                 
                };

                await _unitOfWork.ContactUs.AddAsync(contactUs);
                _unitOfWork.Complete();

                var AddedContactUs = _unitOfWork.ContactUsView.Find(c => c.id== contactUs.Id);
                {
                    return Ok(new
                    {
                        result = contactUs,
                        rank = AddedContactUs.RowNo,
                        totalCount = _unitOfWork.ContactUsView.CountAsync()
                    });
                }

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [Authorize]
        // PUT api/ContactUs/5
        [HttpPut("{id}")]

        public async Task<IActionResult> Put(int id, [FromBody] ContactUsDto dto)
        {
            int userId = GetUserId();


            if (dto == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }

            try
            {
                var ContactUs = _unitOfWork.ContactUs.GetById(id);
                if (ContactUs == null || userId == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                ContactUs.UserId = userId;
                ContactUs.Name = dto.Name;
                ContactUs.Phone = dto.Phone;
                ContactUs.Email = dto.Email;
                ContactUs.Message = dto.Message;


                _unitOfWork.ContactUs.Update(ContactUs);
                _unitOfWork.Complete();

                var AddedContactUs = _unitOfWork.ContactUsView.Find(c => c.id == ContactUs.Id);
                {
                    return Ok(new
                    {
                        result = ContactUs,
                        rank = AddedContactUs.RowNo,
                        totalCount = _unitOfWork.ContactUsView.CountAsync()
                    });
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        // DELETE api/_ContactUs/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            var _ContactUs = _unitOfWork.ContactUs.Find(c => c.Id == id);
            if (_ContactUs == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                _unitOfWork.ContactUs.Delete(_ContactUs);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
    }
}
