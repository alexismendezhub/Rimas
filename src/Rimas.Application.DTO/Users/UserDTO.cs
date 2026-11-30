using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rimas.Application.DTO.Users
{
    [Serializable]
    public class UserDTO
    {
        public string Id { get; set; }
        public string GivenName { get; set; }
        public string FamilyName { get; set; }
        public string Email { get; set; }

        [ProtectedPersonalData]
        public string? Password { get; set; }
        [ProtectedPersonalData]
        public string? ConfirmPassword { get; set; }

        public bool IsUser { get; set; }
        public bool IsAdmin { get; set; }

    }
}
