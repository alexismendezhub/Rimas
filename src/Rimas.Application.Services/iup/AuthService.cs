using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rimas.Application.Models;
using Rimas.Persistence.Entities.iup;
using Rimas.Persistence.UoW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.Services.iup
{
    public class AuthService : IAuthService
    {
        IiUpRepository<AspNetUser, string> _applicationUserRepo;
        IiUpUnitOfWork _iUpUnitOfWork;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IiUpUnitOfWork iUpUnitOfWork
            , ILogger<AuthService> logger)
        {
            _iUpUnitOfWork = iUpUnitOfWork;
            _applicationUserRepo = _iUpUnitOfWork.Repository<AspNetUser, string>();
            _logger = logger;
        }

        public async Task<ApplicationUser> GetUserByUsername(string username)
        {
            try
            {
                var user = await _applicationUserRepo.Get()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.UserName.ToLower() == username.ToLower());

                if (user != null)
                {
                    return user.Cast<ApplicationUser>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

    }
}
