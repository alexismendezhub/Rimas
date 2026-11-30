using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.ResponseModels
{
    public partial class GenericResponse
    {
        public GenericResponse()
        {

        }
        public object Result { get; set; }
        public bool Success { get; set; }
        public List<string> Messages { get; set; }
        public List<string> Errors { get; set; }
    }
}
