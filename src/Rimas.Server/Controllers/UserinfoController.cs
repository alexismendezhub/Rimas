using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Rimas.Application.Models;
using Rimas.Server.Middleware;

namespace AuthorizationServer.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class UserinfoController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        ILogger<UserinfoController> _logger;

        public UserinfoController(UserManager<ApplicationUser> userManager
            , ILogger<UserinfoController> logger
            )
        {
            _userManager = userManager;

            _logger = logger;
        }

        //
        // GET: /api/userinfo
        [Authorize]
        [HttpGet("userinfo"), Produces("application/json")]
        public async Task<IActionResult> Userinfo()
        {
            try
            {
                //var user = await _userManager.GetUserAsync(User);
                var user = (ApplicationUser)HttpContext.Items["User"] ?? null;

                if (user == null)
                {
                    return Challenge("Bearer");
                }

                var userRoles = await _userManager.GetRolesAsync(user);

                var result = new
                {
                    id = user.Id.ToString()
                    ,
                    userId = user.Id.ToString()
                    ,
                    givenName = user.GivenName
                ,
                    familyName = user.FamilyName
                ,
                    email = user.Email
                ,
                    roles = userRoles?.ToArray()
                    ,
                    isAdmin = user.IsAdmin
                    ,
                    isUser = user.IsUser
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.ToString());
            }
            
            return Json(null);
        }
    }
}
