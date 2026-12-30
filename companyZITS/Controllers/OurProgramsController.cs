using companyZITS.Core.ModelDto;
using companyZITS.Api.Helpers;
using companyZITS.Core.Models;
using companyZITS.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using companyZITS.Core.ModelDto;
using companyZITS.Services.IServices;
using companyZITS.Core.IRepositories;
using companyZITS.EF.Helpers;
using companyZITS.Core.SearchModels;
using companyZITS.Core.Helpers;

namespace companyZITS.Api.Controllers
{
 
    [Route("api/[controller]")]
    [ApiController]
    public class OurProgramsController : ControllerBase
    {
        int MenuId = 7;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IImageService _imageService;
        private readonly IStringLocalizer<OurProgramsController> _localizer;
        public OurProgramsController(IStringLocalizer<OurProgramsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.OurProgramSM sm)
        {
            try
            {
                Expression<Func<OurProgramsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.Name_Ar.Contains(filterParams.SearchValue) ||
                                                     c.Name_En.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.Id == null || c.Id == sm.Id) 


                                                   );

                var _list = _unitOfWork.OurProgramsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<OurProgramsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var Program = await _unitOfWork.OurProgramsView.FindAsync(c => c.Id == id );
                if (Program != null)
                {
                    return Ok(new { result = Program, rank = Program.RowNo, totalCount = await _unitOfWork.OurProgramsView.CountAsync() });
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
                var OurPrograms = _unitOfWork.OurProgramsView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (OurPrograms != null)
                {
                    return Ok(new { result = OurPrograms, rank = OurPrograms.RowNo, totalCount = await _unitOfWork.OurProgramsView.CountAsync() });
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
                var OurPrograms = _unitOfWork.OurProgramsView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (OurPrograms != null)
                    return Ok(new
                    {
                        result = OurPrograms,
                        rank = OurPrograms.RowNo,
                        totalCount = await _unitOfWork.OurProgramsView.CountAsync()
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
                var OurPrograms = _unitOfWork.OurProgramsView
                   .GetAll()
                   .Where(c =>  c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (OurPrograms != null)
                    return Ok(new
                    {
                        result = OurPrograms,
                        rank = OurPrograms.RowNo,
                        totalCount = await _unitOfWork.OurProgramsView.CountAsync()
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
                var OurPrograms = _unitOfWork.OurProgramsView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (OurPrograms != null)
                    return Ok(new
                    {
                        result = OurPrograms,
                        rank = OurPrograms.RowNo,
                        totalCount = await _unitOfWork.OurProgramsView.CountAsync()
                    });
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("PreparedForInsert")]
        public async Task<IActionResult> PreparedForInsert()
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var last = _unitOfWork.OurPrograms.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.OurProgramsView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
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
                    totalCount = await _unitOfWork.OurProgramsView.CountAsync()
                });
               
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Dtos.OurProgramDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var obj = new OurProgram()
                {
                    ProgramId=dto.ProgramId,  //ProgramId From CMS 
                    Name_Ar = dto.Name_Ar,
                    Name_En = dto.Name_En,
                    Description1 = dto.Description1,
                    Description2 = dto.Description2,
                    DownloadLink=dto.DownloadLink,
                    InsertedUserId = GetUserId(),
                    IsInTop = dto.IsInTop,
                    IsDeleted = false,
                    InsertedDate = DateTime.Now.GetLocalDateTime(),
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    PhotoTitle = dto.Photo.PhotoTitle,
                    PhotoDiscription = dto.Photo.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "ProgramPhotos");
                }

                var _Program = await _unitOfWork.OurPrograms.AddAsync(obj);
                _unitOfWork.Complete();

                var AddedProgram = _unitOfWork.OurProgramsView.Find(c => c.Id == obj.Id);

                return Ok(new
                {
                    result = _Program,
                    rank = AddedProgram.RowNo,
                    totalCount = await _unitOfWork.OurProgramsView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.OurProgramPutDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var _Programs = _unitOfWork.OurPrograms.GetById(id);
                if (_Programs == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                _Programs.ProgramId = dto.ProgramId;
                _Programs.Name_Ar = dto.Name_Ar;
                _Programs.Name_En = dto.Name_En;
                _Programs.Description1 = dto.Description1;
                _Programs.Description2 = dto.Description2;
                _Programs.LastModifiedUserId = userId;
                _Programs.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _Programs.IsInTop = dto.IsInTop;
                _Programs.DownloadLink = dto.DownloadLink;
                var _Program = _unitOfWork.OurPrograms.Update(_Programs);

                _unitOfWork.Complete();

                var AddedProgram = _unitOfWork.OurProgramsView.Find(c => c.Id == _Programs.Id);

                return Ok(new
                {
                    result = _Program,
                    rank = AddedProgram.RowNo,
                    totalCount =await _unitOfWork.OurProgramsView.CountAsync()
                });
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
        public IActionResult UpdatePhoto(int id, [FromBody] Dtos.OurProgramPhotoDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var _Programs = _unitOfWork.OurPrograms.GetById(id);
                if (_Programs == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });
               
                var PhotoURL = _Programs.PhotoURL;
                _Programs.PhotoTitle = dto.PhotoTitle;
                _Programs.PhotoDiscription = dto.PhotoDiscription;
                _Programs.LastModifiedUserId = userId;
                _Programs.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                var _Program = _unitOfWork.OurPrograms.Update(_Programs);
                _imageService.DeleteFile(PhotoURL);

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    _Program.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "ProgramPhotos");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                var program = _unitOfWork.OurPrograms.Update(_Program);
                _unitOfWork.Complete();

                return Ok(program);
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
            int userId = GetUserId();

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _OurPrograms = _unitOfWork.OurPrograms.Find(c => c.Id == id && c.IsDeleted != true);
            if (_OurPrograms == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = _OurPrograms.PhotoURL;
                _OurPrograms.PhotoURL = null;
                _OurPrograms.LastModifiedUserId = userId;
                _OurPrograms.LastModifiedDate = DateTime.Now.GetLocalDateTime();
               
                _unitOfWork.OurPrograms.Update(_OurPrograms);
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
            var _OurProgram = _unitOfWork.OurPrograms.Find(c => c.Id == id && c.IsDeleted != true);
            if (_OurProgram == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();

                var PhotoURL = _OurProgram.PhotoURL;
                _OurProgram.PhotoURL = null;
                _OurProgram.LastModifiedUserId = userId;
                _OurProgram.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _OurProgram.IsDeleted = true;

                _unitOfWork.OurPrograms.Update(_OurProgram);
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
