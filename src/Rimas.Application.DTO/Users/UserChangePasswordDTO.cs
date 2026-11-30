using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rimas.Application.DTO.Users
{
    [Serializable]
    public class UserChangePasswordDTO
    {
        public string Id { get; set; }
        [ProtectedPersonalData]
        public string ExistingPassword { get; set; }
        [ProtectedPersonalData]
        public string Password { get; set; }
        [ProtectedPersonalData]
        public string ConfirmPassword { get; set; }
    }
}
