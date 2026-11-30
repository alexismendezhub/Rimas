using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.InputModels.Common
{
    public partial class BaseInputModel
    {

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
