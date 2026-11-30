using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Rimas.Persistence.UoW;
using Rimas.Application.Models;
using Microsoft.EntityFrameworkCore;
using Rimas.Application.DTO.Users;
using Microsoft.AspNetCore.Identity;
using Rimas.Persistence.Entities.iup;
using Microsoft.Extensions.Logging;

namespace Rimas.Application.Services.iup
{
    public class UserService : IUserService
    {
        //protected IHISContext _hisContext { get; set; }
        protected IiUpUnitOfWork _unitOfWork { get; set; }
        protected IiUpRepository<AspNetUser, string> _userRepo { get; set; }
        //protected IiUpRepository<ApplicationUserSession> _facSessRepo;
        protected AspNetUser _user;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        private List<string> _messages;
        private List<string> _errors;
        private bool _success;

        private readonly ILogger<UserService> _logger;

        public List<string> Messages()
        {
            return _messages;
        }

        public List<string> Errors()
        {
            return _errors;
        }

        public bool Success()
        {
            return _success;
        }

        public void AddMessage(string message)
        {
            _messages.Add(message);
        }

        public ApplicationUser Single(bool ifNullReturnDefault = false)
        {
            return (ifNullReturnDefault && _user == null ? new ApplicationUser() : _user.Cast<ApplicationUser>());
        }

        public UserDTO ToDTO()
        {
            return (_user == null ? new UserDTO() : new UserDTO()
            {
                Id = _user.Id.ToString(),
                GivenName = _user.GivenName,
                FamilyName = _user.FamilyName,
                Email = _user.Email,
                IsAdmin = _user.IsAdmin
            });
        }

        public ApplicationUser ToApplicationUser()
        {
            return _user.Cast<ApplicationUser>();
        }

        public AspNetUser ToAspnetuser()
        {
            return _user.Cast<AspNetUser>();
        }

        public UserService(UserManager<ApplicationUser> userManager
            , RoleManager<ApplicationRole> roleManager
            , IiUpUnitOfWork unitOfWork
            , ILogger<UserService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;

            _messages = new List<string>();
            _errors = new List<string>();

            _unitOfWork = unitOfWork;
            _userRepo = _unitOfWork.Repository<AspNetUser, string>();
            _logger = logger;
            //_facSessRepo = _unitOfWork.Repository<ApplicationUserSession>();
        }

        public async Task<bool> ValidateData(string id
            , string firstName
            , string lastName
            , string email)
        {
            var emails = new List<AspNetUser>();

            if (!string.IsNullOrWhiteSpace(id))
            {
                emails = await _userRepo.Get()
                    .Where(p => p.Email.ToLower() == email.ToLower() && p.Id != id)
                    .ToListAsync();
            }
            else
            {
                emails = await _userRepo.Get()
                    .Where(p => p.Email.ToLower() == email.ToLower())
                    .ToListAsync();
            }

            if (emails.Any())
            {
                _messages.Add("Email already exists.");
            }

            if (string.IsNullOrWhiteSpace(firstName))
            {
                _messages.Add("Name required.");
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                _messages.Add("Last Name required.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                _messages.Add("Email required.");
            }

            return _messages.Count == 0;
        }

        public async Task<ApplicationUser> Create(string firstName
            , string lastName
            , string email
            , string password
            , bool isUser
            , bool isAdmin
            , string userId = "")
        {
            var user = new ApplicationUser();

            try
            {
                _success = await ValidateData(""
                    , firstName
                    , lastName
                    , email);

                if (!_success)
                    return null;

                user = new ApplicationUser
                {
                    Id = Guid.NewGuid().ToString()
                    ,
                    GivenName = firstName
                    ,
                    FamilyName = lastName
                    ,
                    UserName = email
                    ,
                    Email = email
                    ,
                    IsUser = isUser
                    ,
                    IsAdmin = isAdmin
                    ,
                    SysCreatedBy = userId
                    ,
                    PasswordHash2 = password
                };

                var result = await _userManager.CreateAsync(user, password);

                user = await _userManager.FindByEmailAsync(user.Email);

                if (isAdmin)
                {
                    var a = _roleManager.Roles.FirstOrDefault(r => r.Name.ToLower() == "administrators");
                    var u = _roleManager.Roles.FirstOrDefault(r => r.Name.ToLower() == "users");
                    if (a != null)
                        await _userManager.AddToRoleAsync(user, "administrators");
                    if (u != null)
                        await _userManager.AddToRoleAsync(user, "users");
                }
                else
                {
                    var u = _roleManager.Roles.FirstOrDefault(r => r.Name.ToLower() == "users");
                    if (u != null)
                        await _userManager.AddToRoleAsync(user, "users");
                }
            }
            catch (Exception ex)
            {
                _errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, ex.Message);
            }

            return user;
        }

        public async Task<ApplicationUser> Update(string id
            , string firstName
            , string lastName
            , string email
            , string password
            , bool isUser
            , bool isAdmin
            , string userId = "")
        {
            try
            {
                _success = await ValidateData(id
                    , firstName
                    , lastName
                    , email);

                if (!_success)
                    return null;

                var user = await GetById(id);

                _user = user.Cast<AspNetUser>();

                _user.GivenName = firstName;
                _user.FamilyName = lastName;
                _user.IsUser = isUser;
                _user.IsAdmin = isAdmin;
                _user.SysLastEditedBy = userId;
                _user.SysLastEditedOn = DateTime.UtcNow;

                if (isAdmin)
                {
                    var a = _roleManager.Roles.FirstOrDefault(r => r.Name.ToLower() == "administrators");
                    var u = _roleManager.Roles.FirstOrDefault(r => r.Name.ToLower() == "users");
                    if (a != null)
                        _user.Roles.Add(a.Cast<AspNetRole>());
                    if (u != null)
                        _user.Roles.Add(u.Cast<AspNetRole>());
                }
                else
                {
                    var u = _roleManager.Roles.FirstOrDefault(r => r.Name.ToLower() == "users");
                    if (u != null)
                        _user.Roles.Add(u.Cast<AspNetRole>());
                }

                _userRepo.Update(_user);
                _userRepo.Save();
            }
            catch (Exception ex)
            {
                _errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, ex.Message);
            }

            return _user.Cast<ApplicationUser>();
        }

        public async Task<ApplicationUser> Update(string id
            , string firstName
            , string lastName
            , string userId = "")
        {
            try
            {
                _success = await ValidateData(id
                    , firstName
                    , lastName
                    , "#");

                if (!_success)
                    return null;

                var user = await GetById(id);

                _user = user.Cast<AspNetUser>();

                _user.GivenName = firstName;
                _user.FamilyName = lastName;
                _user.SysLastEditedBy = userId;
                _user.SysLastEditedOn = DateTime.UtcNow;

                _userRepo.Update(_user);
                _userRepo.Save();
            }
            catch (Exception ex)
            {
                _errors.Add(string.Format("{0} {1} {2}", ex.Message, ex.StackTrace, ex.InnerException?.Message ?? ""));
                _logger.LogError(ex, ex.Message);
            }

            return _user.Cast<ApplicationUser>();
        }

        public async Task<bool> ChangePassword(string id
            , string existingPassword
            , string password
            , string confirmPassword
            , string userId = "")
        {
            var user = await GetById(id);

            _user = user.Cast<AspNetUser>();

            if (string.IsNullOrWhiteSpace(existingPassword))
            {
                _messages.Add("Existing password required.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                _messages.Add("New password required.");
            }

            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                _messages.Add("Confirm password required.");
            }

            if (password != confirmPassword)
            {
                _messages.Add("Confirm password required.");
            }

            if (_messages.Count > 0)
            {
                _success = false;
                return false;
            }

            var result = await _userManager.ChangePasswordAsync(user, existingPassword, password);

            if (result.Errors.Any())
            {
                _errors.AddRange(result.Errors.Select(e => string.Format("{0} {1}", e.Code ?? "", e.Description ?? "")).ToList());
                _success = false;
                return false;
            }
            else
            {
                _user = user.Cast<AspNetUser>();

                _user.SysLastEditedBy = userId;
                _user.SysLastEditedOn = DateTime.UtcNow;
                _user.PasswordHash2 = password;

                _userRepo.Update(_user);
                _userRepo.Save();

                _success = true;
            }

            return true;
        }

        public async Task<List<ApplicationUser>> GetAll()
        {
            var result = await _userRepo.Get()
                .Where(x => true)
                .Select(x => x.Cast<ApplicationUser>())
                .ToListAsync();

            return result;
        }

        public async Task<ApplicationUser> GetById(string id)
        {
            var result = await _userManager.FindByIdAsync(id);

            if (result != null)
            {
                //result.IsAdmin = await _userManager.IsInRoleAsync(result, "ADMINISTRATORS");
            }

            return result;
        }

        public async Task<ApplicationUser> FindByIdAsync(string id)
        {
            return await GetById(id);
        }

        public async Task<ApplicationUser> FindByNameAsync(string name)
        {
            var result = await _userRepo.Get()
                .Where(x => (x.FamilyName ?? "" + " " + x.GivenName ?? "").StartsWith(name))
                .SingleOrDefaultAsync();
            var user = result.Cast<ApplicationUser>();

            return user;
        }

        public async Task<ApplicationUser> CreateAsync(ApplicationUser user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);

            user = await _userManager.FindByEmailAsync(user.Email);

            return user;
        }

        public async Task<ApplicationUser> UpdateAsync(ApplicationUser user)
        {
            var result = await Update(user.Id.ToString(), user.GivenName, user.FamilyName, user.Email, "", user.IsUser, user.IsAdmin);

            user = await GetById(user.Id);

            return user;
        }

        public async Task<bool> Delete(string id)
        {
            var user = await GetById(id);
            _user = user.Cast<AspNetUser>();

            var result = await _userManager.DeleteAsync(user);

            return true;
        }

        public async Task<IdentityResult> DeleteAsync(ApplicationUser user)
        {
            var result = await _userManager.DeleteAsync(user);

            return result;
        }
    }
}
