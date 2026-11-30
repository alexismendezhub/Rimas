using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rimas.Application.Models
{
    public class ApplicationRole : IdentityRole<string>
    {
        public ApplicationRole()
        {
        }

        public ApplicationRole(string roleName) : base(roleName)
        {
        }

        public override string Id { get; set; }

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
