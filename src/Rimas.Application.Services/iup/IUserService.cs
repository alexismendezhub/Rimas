using Microsoft.AspNetCore.Identity;
using Rimas.Application.DTO.Users;
using Rimas.Application.Models;
using Rimas.Persistence.Entities.iup;

namespace Rimas.Application.Services.iup
{
    public interface IUserService
    {
        Task<bool> ChangePassword(string id, string existingPassword, string password, string confirmPassword, string userId = "");
        Task<ApplicationUser> Create(string firstName, string lastName, string email, string password, bool isUser, bool isAdmin, string userId = "");
        Task<ApplicationUser> CreateAsync(ApplicationUser user, string password);
        Task<bool> Delete(string id);
        Task<IdentityResult> DeleteAsync(ApplicationUser user);
        List<string> Errors();
        Task<ApplicationUser> FindByIdAsync(string id);
        Task<ApplicationUser> FindByNameAsync(string name);
        Task<List<ApplicationUser>> GetAll();
        Task<ApplicationUser> GetById(string id);
        List<string> Messages();
        public void AddMessage(string message);
        ApplicationUser Single(bool ifNullReturnDefault = false);
        bool Success();
        ApplicationUser ToApplicationUser();
        AspNetUser ToAspnetuser();
        UserDTO ToDTO();
        Task<ApplicationUser> Update(string id, string firstName, string lastName, string email, string password, bool isUser, bool isAdmin, string userId = "");
        Task<ApplicationUser> Update(string id
            , string firstName
            , string lastName
            , string userId = "");
        Task<ApplicationUser> UpdateAsync(ApplicationUser user);
        Task<bool> ValidateData(string id, string firstName, string lastName, string email);
    }
}