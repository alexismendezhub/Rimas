using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
//using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using System;
using Microsoft.Extensions.Logging;

using Microsoft.AspNetCore.Identity;
using Rimas.Application.ResponseModels;
using Rimas.Application.Models;
using Rimas.Application.DTO.Users;
using Rimas.Application.Services.iup;
using Rimas.Persistence.Data;
using Rimas.Persistence.Entities.iup;
using Rimas.Server.Middleware;

namespace Rimas.Server.Controllers
{

    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;
        private readonly iUpContext _iupContext;

        public UserController(IUserService userService
            , ILogger<UserController> logger
            , UserManager<ApplicationUser> userManager
            , iUpContext iupContext)
        {
            _userService = userService;
            _logger = logger;
            _userManager = userManager;
            _iupContext = iupContext;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<AspNetUser>>> Get(
                int pageIndex = 0,
                int pageSize = 10,
                string sortColumn = null,
                string sortOrder = null,
                string? filterColumn = null,
                string? filterQuery = null)
        {
            try
            {
                return await ApiResult<AspNetUser>.CreateAsync(
                        _iupContext.AspNetUsers,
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

        [HttpPost]
        [Route("create")]
        public async Task<UserAdminResponse> Create([FromBody] UserDTO user)
        {
            var response = new UserAdminResponse();

            try
            {
                var loggeduser = (ApplicationUser)HttpContext.Items["User"] ?? null;

                var result = await _userService.Create(
                user.GivenName
                , user.FamilyName
                , user.Email
                , user.Password
                , user.IsUser
                , user.IsAdmin
                , loggeduser?.Id ?? ""
                );

                response.Result = result;
                response.Success = _userService.Success();
                response.Messages = _userService.Messages();
                response.Errors = _userService.Errors();
            }
            catch (Exception ex)
            {
                response.Errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, "Exception");
            }

            return response;
        }

        [HttpPost]
        [Route("updateProfile")]
        public async Task<UserAdminResponse> UpdateProfile([FromBody] UserDTO user)
        {
            var response = new UserAdminResponse();

            try
            {
                var loggeduser = (ApplicationUser)HttpContext.Items["User"] ?? null;

                var result = await _userService.Update(
                user.Id.ToString()
                , user.GivenName
                , user.FamilyName
                , loggeduser?.Id ?? ""
                );

                response.Result = result;
                response.Success = _userService.Success();
                response.Messages = _userService.Messages();
                response.Errors = _userService.Errors();
            }
            catch (Exception ex)
            {
                response.Errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, "Exception");
            }

            return response;
        }
        [HttpPost]
        [Route("update")]
        public async Task<UserAdminResponse> Update([FromBody] UserDTO user)
        {
            var response = new UserAdminResponse();

            try
            {
                var loggeduser = (ApplicationUser)HttpContext.Items["User"] ?? null;

                var result = await _userService.Update(
                user.Id.ToString()
                , user.GivenName
                , user.FamilyName
                , user.Email
                , "" //user.PasswordHash
                , user.IsUser
                , user.IsAdmin
                , loggeduser?.Id ?? ""
                );

                response.Result = result;
                response.Success = _userService.Success();
                response.Messages = _userService.Messages();
                response.Errors = _userService.Errors();
            }
            catch (Exception ex)
            {
                response.Errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, "Exception");
            }

            return response;
        }

        [HttpPost]
        [Route("delete")]
        public async Task<bool> Delete([FromQuery] string id)
        {
            try
            {
                return await _userService.Delete(id);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception");
            }

            return false;
        }

        [HttpPost]
        [Route("ResetPassword")]
        public async Task<UserAdminResponse> ResetPassword([FromBody] UserChangePasswordDTO data)
        {
            var response = new UserAdminResponse();

            try
            {
                var user = await _userService.GetById(data.Id);
                var result = false;

                if (user != null)
                {
                    result = await _userService.ChangePassword(
                            data.Id
                            , user.PasswordHash2 ?? ""
                            , data.Password
                            , data.ConfirmPassword
                            , user?.Id ?? ""
                            );

                }

                response.Result = result;
                response.Success = _userService.Success();
                response.Messages = _userService.Messages();
                response.Errors = _userService.Errors();
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, "Exception");
            }

            return response;
        }

        [HttpPost]
        [Route("ChangePassword")]
        public async Task<UserAdminResponse> ChangePassword([FromBody] UserChangePasswordDTO data)
        {
            var response = new UserAdminResponse();

            try
            {
                var user = await _userService.GetById(data.Id);
                var result = false;

                if (user != null)
                {
                    if (user.PasswordHash2 != data.ExistingPassword)
                    {
                        _userService.AddMessage("Existing Password don't match.");
                        result = false;
                    }
                    else
                    {

                        result = await _userService.ChangePassword(
                            data.Id
                            , data.ExistingPassword ?? ""
                            , data.Password
                            , data.ConfirmPassword
                            , user?.Id ?? ""
                            );

                    }
                }

                response.Result = result;
                response.Success = _userService.Success();
                response.Messages = _userService.Messages();
                response.Errors = _userService.Errors();
            }
            catch (Exception ex)
            {
                response.Errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, "Exception");
            }

            return response;
        }

        [HttpGet("GetUserById/{id}", Name = "GetUserById")]
        public async Task<UserAdminResponse> GetUserById(string id)
        {
            UserAdminResponse response = new UserAdminResponse();

            try
            {
                var result = await _userService.GetById(id);

                response.Result = result;
                response.Success = _userService.Success();
                response.Messages = _userService.Messages();
                response.Errors = _userService.Errors();
            }
            catch (Exception ex)
            {
                response.Errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, "Exception");
            }

            return response;
        }

        [HttpGet("GetAllUsers", Name = "GetAllUsers")]
        public async Task<List<ApplicationUser>> GetAllUsers()
        {
            var t = await _userService.GetAll();

            return t;
        }

    }
}
