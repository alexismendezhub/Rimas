using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Rimas.Application.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            //Id = Guid.NewGuid().ToString();
        }

        [Required]
        [StringLength(150)]
        public string GivenName { get; set; }
        [Required]
        [StringLength(150)]
        public string FamilyName { get; set; }

        //public string PasswordHash { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsUser { get; set; }
        public bool Active { get; set; }

        public DateTime AccountExpires { get; set; }

        [Required]
        [StringLength(150)]
        public string SysCreatedBy { get; set; }

        public DateTime SysCreatedOn { get; set; }

        [StringLength(150)]
        public string? SysLastEditedBy { get; set; }

        public DateTime? SysLastEditedOn { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public string? PasswordHash2 { get; set; }
        public DateTime? LastVisitDate { get; set; }

        public T Cast<T>() where T : class
        {
            if (this != null)
            {
                try
                {
                    var jsonSerializerSettings = new JsonSerializerSettings();
                    jsonSerializerSettings.MissingMemberHandling = MissingMemberHandling.Ignore;

                    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(this), jsonSerializerSettings);
                }
                catch (Exception ex)
                {
                    var err = ex.Message;
                }
            }

            return null;
        }
    }
}
