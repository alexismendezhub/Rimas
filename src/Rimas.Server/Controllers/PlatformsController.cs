//using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Rimas.Persistence.Data;
using Rimas.Application.Services.iup;
using Rimas.Application.ResponseModels;
using Rimas.Persistence.Entities.iup;
using Rimas.Application.ViewModels.iup;
using Rimas.Server.Models;
using Rimas.Application.Models;
using Rimas.Server.Middleware;

namespace Rimas.Server.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/Platforms")]
    public class PlatformsController : ControllerBase
    {

        IPlatformsControllerService _platformsService;
        private readonly ILogger<PlatformsController> _logger;
        private UserManager<ApplicationUser> _userManager;
        private readonly iUpContext _iupContext;

        public PlatformsController(
            IPlatformsControllerService platformsService
            , ILogger<PlatformsController> logger
            , UserManager<ApplicationUser> userManager
            , iUpContext iupContext
            )
        {
            _platformsService = platformsService;
            _logger = logger;
            _userManager = userManager;
            _iupContext = iupContext;
        }

        //[HttpGet("GetSubAccounts/{pageIndex?}/{pageSize?}/{sortColumn?}/{sortOrder?}/{filterColumn?}/{filterQuery?}")]
        [HttpGet]
        public async Task<ActionResult<ApiResult<Platform>>> Get(
                int pageIndex = 0,
                int pageSize = 10,
                string sortColumn = null,
                string sortOrder = null,
                string? filterColumn = null,
                string? filterQuery = null)
        {
            try
            {
                return await ApiResult<Platform>.CreateAsync(
                        _iupContext.Platforms,
                        pageIndex,
                        pageSize,
                        sortColumn,
                        sortOrder,
                        filterColumn,
                        filterQuery);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }

            return null;
        }

        //[HttpGet]
        //public async Task<GenericResponse> GetAll()
        //{
        //    var response = new GenericResponse();

        //    try
        //    {
        //        var result = await _subAccountsService.GetAll();
        //        response.Result = result;

        //    }
        //    catch(Exception ex)
        //    {
        //        response.Success = false;
        //        response.Errors = new List<string>();
        //        response.Errors.Add(ex.Message);
        //    }

        //    return response;
        //}

        [HttpGet("GetById/{id}")]
        public async Task<GenericResponse> GetById(int id)
        {
            var response = new GenericResponse();

            try
            {
                var result = await _platformsService.GetById(id);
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


        [HttpPost("create")]
        public async Task<GenericResponse> Create(PlatformVm model)
        {
            var response = new GenericResponse();

            try
            {
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;

                //model.Id = Guid.NewGuid().ToString();
                model.SysCreatedBy = user.UserName;
                model.SysCreatedOn = DateTime.UtcNow;

                model = await _platformsService.Create(model);

                response.Success = true;
                response.Result = model;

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

        [HttpPut("update/{id}")]
        public async Task<GenericResponse> Put(string id, PlatformVm model)
        {
            var response = new GenericResponse();

            try
            {
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;

                model.SysLastEditedBy = user.UserName;
                model.SysLastEditedOn = DateTime.UtcNow;

                model = await _platformsService.Update(model);

                response.Success = true;
                response.Result = model;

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

        [HttpDelete("delete/{id}")]
        public async Task<GenericResponse> Delete(int id)
        {
            var response = new GenericResponse();

            try
            {
                var result = await _platformsService.Delete(id);

                response.Success = result;
                response.Result = result;

                if (!result)
                {
                    response.Errors = new List<string>();
                    response.Errors.Add("Delete failed. Maybe its reference else where and can't be deleted.");
                }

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


        [HttpGet("GetMappings")]
        public async Task<ActionResult<ApiResult<Platformmapping>>> GetMappings(
        int platformId = 0,
        int pageIndex = 0,
        int pageSize = 10,
        string sortColumn = null,
        string sortOrder = null,
        string? filterColumn = null,
        string? filterQuery = null)
        {
            try
            {
                return await ApiResult<Platformmapping>.CreateAsync(
                        _iupContext.Platformmappings.Where(p => p.PlatformId == platformId),
                        pageIndex,
                        pageSize,
                        sortColumn,
                        sortOrder,
                        filterColumn,
                        filterQuery);
            }
            catch (Exception ex )
            {
                _logger.LogError(ex, ex.ToString());
            }

            return null;
        }

        [HttpGet("GetMappingById/{id}")]
        public async Task<GenericResponse> GetMappingById(int id)
        {
            var response = new GenericResponse();

            try
            {
                var result = await _platformsService.GetMappingById(id);
                response.Result = result;
                response.Success = true;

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

        [HttpPost("createMapping")]
        public async Task<GenericResponse> CreateMapping(PlatformMappingVm model)
        {
            var response = new GenericResponse();

            try
            {
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;

                //model.Id = Guid.NewGuid().ToString();
                model.SysCreatedBy = user.UserName;
                model.SysCreatedOn = DateTime.UtcNow;

                model = await _platformsService.CreateMapping(model);

                response.Success = true;
                response.Result = model;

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

        [HttpPut("updateMapping/{id}")]
        public async Task<GenericResponse> UpdateMapping(string id, PlatformMappingVm model)
        {
            var response = new GenericResponse();

            try
            {
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;

                model.SysLastEditedBy = user.UserName;
                model.SysLastEditedOn = DateTime.UtcNow;

                model = await _platformsService.UpdateMapping(model);

                response.Success = true;
                response.Result = model;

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

        [HttpDelete("deleteMapping/{id}")]
        public async Task<GenericResponse> DeleteMapping(int id)
        {
            var response = new GenericResponse();

            try
            {
                await _platformsService.DeleteMapping(id);

                response.Success = true;
                response.Result = true;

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
}