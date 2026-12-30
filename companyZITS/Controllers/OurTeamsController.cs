using companyZITS.Core.ModelDto;
using companyZITS.Api.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.Models;
using companyZITS.Core;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using companyZITS.EF.Helpers;
using companyZITS.Api.Dtos;
using companyZITS.Core.SearchModels;
using companyZITS.Core.Helpers;

namespace companyZITS.Api.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class OurTeamsController : ControllerBase
    {
        int MenuId = 8;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<OurTeamsController> _localizer;

        public OurTeamsController(IStringLocalizer<OurTeamsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _localizer = localizer;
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.OurTeamSM sm)
        {
            try
            {
                Expression<Func<OurTeamsView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Title.Contains(filterParams.SearchValue) ||
                     c.Name.Contains(filterParams.SearchValue))

                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id)
                );

                var _list = _unitOfWork.OurTeamsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<OurTeamsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, totalPages = list.TotalPages });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while processing the request.", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {

            try
            {
                var OurTeam = await _unitOfWork.OurTeamsView.FindAsync(c => c.Id == id);

                if (OurTeam != null)
                {
                    return Ok(new { result = OurTeam, rank = OurTeam.RowNo, totalCount = await _unitOfWork.OurTeamsView.CountAsync() });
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
        [HttpGet("First")]
        public async Task<IActionResult> First()
        {
            try
            {
                var OurTeam = _unitOfWork.OurTeamsView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (OurTeam != null)
                {
                    return Ok(new { result = OurTeam, rank = OurTeam.RowNo, totalCount = await _unitOfWork.OurTeamsView.CountAsync() });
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

        [HttpGet("Next/{rank}")]
        public async Task<IActionResult> Next(int rank)
        {
            try
            {
                var OurTeam = _unitOfWork.OurTeamsView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (OurTeam != null)
                    return Ok(new
                    {
                        result = OurTeam,
                        rank = OurTeam.RowNo,
                        totalCount = await _unitOfWork.OurTeamsView.CountAsync()
                    });

                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("Previous/{rank}")]
        public async Task<IActionResult> Previous(int rank)
        {
            try
            {
                var OurTeam = _unitOfWork.OurTeamsView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (OurTeam != null)
                    return Ok(new
                    {
                        result = OurTeam,
                        rank = OurTeam.RowNo,
                        totalCount = await _unitOfWork.OurTeamsView.CountAsync()
                    });
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("Last")]
        public async Task<IActionResult> Last()
        {
            try
            {
                var OurTeam = _unitOfWork.OurTeamsView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (OurTeam != null)
                    return Ok(new
                    {
                        result = OurTeam,
                        rank = OurTeam.RowNo,
                        totalCount = await _unitOfWork.OurTeamsView.CountAsync()
                    });
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
       
        [HttpGet("PreparedForInsert")]
        public async Task<IActionResult> PreparedForInsert()
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var last = _unitOfWork.OurTeams.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.OurTeamsView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

                long rank = 0;
                long id = 0;
                if (last != null)
                {
                    id = last.Id;
                    if (lastView == null)
                        rank = 0;
                    else
                        rank = lastView.RowNo ?? 0;
                }
                return Ok(new
                {
                    id = id + 1,
                    rank = rank + 1,
                    totalCount = await _unitOfWork.OurTeamsView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OurTeamDTO dto)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            try
            {
                var OurTeam = new OurTeam
                {
                    Name = dto.Name,
                    Title = dto.Title,
                    InsertedDate = DateTime.Now.GetLocalDateTime(),
                    InsertedUserId = GetUserId(),
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    PhotoTitle = dto.Photo.PhotoTitle,
                    PhotoDiscription = dto.Photo.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    OurTeam.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "OurTeamsPhoto");
                }

                await _unitOfWork.OurTeams.AddAsync(OurTeam);
                _unitOfWork.Complete();

                var AddedClient = _unitOfWork.OurTeamsView.Find(c => c.Id == OurTeam.Id);

                return Ok(new
                {
                    result = OurTeam,
                    rank = AddedClient.RowNo,
                    totalCount = await _unitOfWork.OurTeamsView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.OurTeamPutDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var OurTeam = _unitOfWork.OurTeams.Find(c => c.Id == id && c.IsDeleted != true);
                if (OurTeam == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                OurTeam.Name = dto.Name;
                OurTeam.Title = dto.Title;
                OurTeam.LastModifiedUserId = userId;
                OurTeam.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.OurTeams.Update(OurTeam);
                _unitOfWork.Complete();

                var AddedClientt = _unitOfWork.OurTeamsView.Find(c => c.Id == OurTeam.Id);
                {
                    return Ok(new
                    {
                        result = OurTeam,
                        rank = AddedClientt.RowNo,
                        totalCount = await _unitOfWork.OurTeamsView.CountAsync()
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
        [HttpPut("UpdatePhoto/{id}")]
        public IActionResult UpdatePhoto(int id, [FromBody] Dtos.PhotoDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var OurTeam = _unitOfWork.OurTeams.Find(c => c.Id == id && c.IsDeleted != true);
                if (OurTeam == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                OurTeam.PhotoTitle = dto.PhotoTitle;
                OurTeam.PhotoDiscription = dto.PhotoDiscription;
                OurTeam.LastModifiedUserId = userId;
                OurTeam.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.OurTeams.Update(OurTeam);
                _imageService.DeleteFile(OurTeam.PhotoURL);

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    OurTeam.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "OurTeamsPhoto");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.OurTeams.Update(OurTeam);
                _unitOfWork.Complete();
                return Ok(OurTeam);
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpDelete("DeletePhoto/{id}")]
        public IActionResult DeletePhoto(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var OurTeam = _unitOfWork.OurTeams.Find(c => c.Id == id && c.IsDeleted != true);
            if (OurTeam == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                var PhotoURL = OurTeam.PhotoURL;
                OurTeam.PhotoURL = null;
                OurTeam.LastModifiedUserId = GetUserId();
                OurTeam.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.OurTeams.Update(OurTeam);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var OurTeam = _unitOfWork.OurTeams.Find(c => c.Id == id && c.IsDeleted != true);
            if (OurTeam == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                var PhotoURL = OurTeam.PhotoURL;
                OurTeam.PhotoURL = null;
                OurTeam.LastModifiedUserId = GetUserId();
                OurTeam.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                OurTeam.IsDeleted = true;
                _unitOfWork.OurTeams.Update(OurTeam);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
    }
}
