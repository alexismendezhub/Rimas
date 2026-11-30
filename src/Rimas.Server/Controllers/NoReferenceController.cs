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
using System.Reflection;
using Rimas.Server.Middleware;

namespace Rimas.Server.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/No-Reference")]
    public class NoReferenceController : ControllerBase
    {

        INoReferenceControllerService _noReferenceService;
        private readonly ILogger<NoReferenceController> _logger;
        private UserManager<ApplicationUser> _userManager;

        public NoReferenceController(
            INoReferenceControllerService noReferenceService
            , ILogger<NoReferenceController> logger
            , UserManager<ApplicationUser> userManager
            )
        {
            _noReferenceService = noReferenceService;
            _logger = logger;
            _userManager = userManager;
        }

        //[HttpGet("GetSubAccounts/{pageIndex?}/{pageSize?}/{sortColumn?}/{sortOrder?}/{filterColumn?}/{filterQuery?}")]
        [HttpGet]
        public async Task<ActionResult<ApiResult<NoReferenceVm>>> Get(
                int pageIndex = 0,
                int pageSize = 10,
                string sortColumn = null,
                string sortOrder = null,
                string? filterColumn = null,
                string? filterQuery = null)
        {
            try
            {

                var result = _noReferenceService.GetAll().Result.Take(1000000).ToList();
                var count = result.Count();

                switch (filterColumn)
                {
                    case "key":
                        result = result.Where(p => p.Key.Contains(filterQuery)).ToList();
                        break;
                    case "keyType":
                        result = result.Where(p => p.KeyType.Contains(filterQuery)).ToList();
                        break;
                    case "account":
                        result = result.Where(p => p.Account.Contains(filterQuery)).ToList();
                        break;
                    case "title":
                        result = result.Where(p => p.Title.Contains(filterQuery)).ToList();
                        break;
                    case "platform":
                        result = result.Where(p => p.Platform.Contains(filterQuery)).ToList();
                        break;
                    case "fileName":
                        result = result.Where(p => p.FileName.Contains(filterQuery)).ToList();
                        break;
                }

                if (!string.IsNullOrEmpty(sortColumn)
                    && IsValidProperty<NoReferenceVm>(sortColumn))
                {
                    sortOrder = !string.IsNullOrEmpty(sortOrder)
                        && sortOrder.ToUpper() == "ASC"
                        ? "ASC"
                        : "DESC";

                    switch (sortOrder)
                    {
                        case "ASC":

                            switch (filterColumn)
                            {
                                case "key":
                                    result = result.OrderBy(p => p.Key).ToList();
                                    break;
                                case "keyType":
                                    result = result.OrderBy(p => p.KeyType).ToList();
                                    break;
                                case "account":
                                    result = result.OrderBy(p => p.Account).ToList();
                                    break;
                                case "title":
                                    result = result.OrderBy(p => p.Title).ToList();
                                    break;
                                case "platform":
                                    result = result.OrderBy(p => p.Platform).ToList();
                                    break;
                                case "fileName":
                                    result = result.OrderBy(p => p.FileName).ToList();
                                    break;
                            }

                            break;
                        case "DESC":

                            switch (filterColumn)
                            {
                                case "key":
                                    result = result.OrderByDescending(p => p.Key).ToList();
                                    break;
                                case "keyType":
                                    result = result.OrderByDescending(p => p.KeyType).ToList();
                                    break;
                                case "account":
                                    result = result.OrderByDescending(p => p.Account).ToList();
                                    break;
                                case "title":
                                    result = result.OrderByDescending(p => p.Title).ToList();
                                    break;
                                case "platform":
                                    result = result.OrderByDescending(p => p.Platform).ToList();
                                    break;
                                case "fileName":
                                    result = result.OrderByDescending(p => p.FileName).ToList();
                                    break;
                            }
                            break;
                    }
                }

                result = result.Skip(pageIndex * pageSize)
                    .Take(pageSize)
                    .ToList();

                return ApiResult<NoReferenceVm>.Create(
        result,
        count,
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

        /// <summary>
        /// Checks if the given property name exists
        /// to protect against SQL injection attacks
        /// </summary>
        public static bool IsValidProperty<T>(
            string propertyName,
            bool throwExceptionIfNotFound = true)
        {
            var prop = typeof(T).GetProperty(
                propertyName,
                BindingFlags.IgnoreCase |
                BindingFlags.Public |
                BindingFlags.Static |
                BindingFlags.Instance);
            if (prop == null && throwExceptionIfNotFound)
                throw new NotSupportedException(
                    string.Format(
                        "ERROR: Property '{0}' does not exist.",
                        propertyName)
                    );
            return prop != null;
        }

        [HttpGet("GetAll")]
        public async Task<GenericResponse> GetAll()
        {
            var response = new GenericResponse();

            try
            {
                var result = await _noReferenceService.GetAll();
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
}