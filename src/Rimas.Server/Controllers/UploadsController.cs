
//using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rimas.Application.Services.iup;
using Rimas.Persistence.Data;
using Rimas.Server.Models;
using System.Net.Http.Headers;
using Rimas.Managers.iup;
using Rimas.Application.ViewModels.iup;
using Rimas.Persistence.Entities.iup;
using Rimas.Application.ResponseModels;
using Rimas.Application.Models;
using Rimas.Persistence.UoW;
using Microsoft.EntityFrameworkCore;
using Rimas.Server.Middleware;

namespace Rimas.Server.Controllers
{
    [Authorize]
    [Route("api/Uploads")]
    [ApiController]
    public class UploadsController : ControllerBase
    {

        IPlatformsControllerService _platformsService;
        private readonly ILogger<PlatformsController> _logger;
        private UserManager<ApplicationUser> _userManager;
        private readonly iUpContext _iupContext;
        IUploadManager _uploadManager;
        IiUpUnitOfWork _iiUpUnitOfWork;
        IiUpRepository<Importsession, string> _sessionRepo;

        public UploadsController(
            IPlatformsControllerService platformsService
            , ILogger<PlatformsController> logger
            , UserManager<ApplicationUser> userManager
            , IUploadManager uploadManager
            , IiUpUnitOfWork iiUpUnitOfWork
            , iUpContext iupContext
            )
        {
            _platformsService = platformsService;
            _logger = logger;
            _userManager = userManager;
            _iupContext = iupContext;
            _uploadManager = uploadManager;
            _iiUpUnitOfWork = iiUpUnitOfWork;

            _sessionRepo = _iiUpUnitOfWork.Repository<Importsession, string>();
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<Importdetail>>> Get(
                int pageIndex = 0,
                int pageSize = 10,
                string sortColumn = null,
                string sortOrder = null,
                string? filterColumn = null,
                string? filterQuery = null)
        {
            try
            {
                return await ApiResult<Importdetail>.CreateAsync(
                        _iupContext.Importdetails,
                        pageIndex,
                        pageSize,
                        sortColumn,
                        sortOrder,
                        filterColumn,
                        filterQuery);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return null;
        }

        [HttpPost, DisableRequestSizeLimit]
        public async Task<UploadDetailsVm> Upload()
        {
            try
            {
                var formCollection = await Request.ReadFormAsync();
                var file = formCollection.Files.First();
                var platformId = (int.Parse(formCollection.Keys.FirstOrDefault()));
                var year = DateTime.Now.Year; 
                var month = DateTime.Now.Month; 
                var folderName = Path.Combine("cache", "temp");
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                int.TryParse((formCollection.Keys.TakeLast(1).FirstOrDefault() ?? "").ToString(), out month);
                int.TryParse((formCollection.Keys.TakeLast(2).FirstOrDefault() ?? "").ToString(), out year);

                if (!Directory.Exists(pathToSave))
                {
                    Directory.CreateDirectory(pathToSave);
                }

                if (file.Length > 0)
                {
                    var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    var fullPath = Path.Combine(pathToSave, fileName);
                    var dbPath = Path.Combine(folderName, fileName);

                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    var user = (ApplicationUser)HttpContext.Items["User"] ?? null;

                    var result = await _uploadManager.CreateDetails(fullPath, fileName, platformId, year, month, user?.UserName ?? "");

                    return result;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

            }

            return new UploadDetailsVm();
        }

        [HttpGet("GetPlatforms")]
        public async Task<List<SelectListItem>> GetPlatforms()
        {
            try
            {
                var platforms = await _platformsService.GetAll();

                return platforms
                    .Where(p => p.Active == true)
                    .OrderBy(p => p.PlatformName)
                    .Select(p => new SelectListItem() { Text = p.PlatformName, Value = p.Id.ToString() })
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return new List<SelectListItem>();
        }

        [HttpGet("GetDetails")]
        public async Task<UploadDetailsVm> GetDetails()
        {
            try
            {
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;
                
                var result = await _uploadManager.GetDetails(user.UserName);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return new UploadDetailsVm();
        }

        [HttpGet("GetActiveUploads")]
        public async Task<ActionResult<ApiResult<Importdetail>>> GetActiveUploads(
                int pageIndex = 0,
                int pageSize = 10,
                string sortColumn = null,
                string sortOrder = null,
                string? filterColumn = null,
                string? filterQuery = null)
        {
            try
            {
                return await ApiResult<Importdetail>.CreateAsync(
                        _iupContext.Importdetails.Where(p => p.Status == "In progress"),
                        pageIndex,
                        pageSize,
                        sortColumn,
                        sortOrder,
                        filterColumn,
                        filterQuery);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return null;
        }

        [HttpGet("GetStatus/{id}")]
        public async Task<UploadStatusVm> GetStatus(int id)
        {
            try
            {
                var result = await _uploadManager.GetStatus(id);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return new UploadStatusVm();
        }

        [HttpPost("updateDetails")]
        public async Task<UploadDetailsVm> UpdateDetails(Rimas.Application.InputModels.iup.UploadDetailsVm model)
        {
            try
            {
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;
                
                var result = await _uploadManager.UpdateDetails(model.Year.Value, model.Month.Value, user.UserName);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return new UploadDetailsVm();
        }

        [HttpPost("ProcessCsv")]
        public async Task<ActionResult> ProcessCsv(ProcessCsvIm model)
        {
            try
            {
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;
                
                await _uploadManager.ProcessCsv(user.UserName, model.Mappings).ConfigureAwait(false);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return Ok(new { status = "" });

        }

        [HttpDelete("delete/{id}")]
        public async Task<GenericResponse> Delete(int id)
        {
            var response = new GenericResponse();

            try
            {
                var result = await _uploadManager.Delete(id);

                response.Success = result;
                response.Result = result;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Errors = new List<string>();
                response.Errors.Add(ex.Message);
                _logger.LogError(ex, ex.ToString());
            }

            return response;
        }

    }

    public class ProcessCsvIm
    {
        public string? DetailsId { get; set; }
        public List<ColumnMappingVm> Mappings { get; set; }
    }
}
