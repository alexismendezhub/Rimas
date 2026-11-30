using Rimas.Application.Models;

namespace Rimas.Application.Services.iup
{
    public interface IAuthService
    {
        Task<ApplicationUser> GetUserByUsername(string username);
    }
}