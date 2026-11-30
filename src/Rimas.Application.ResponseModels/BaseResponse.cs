using System;
using System.Collections.Generic;
using System.Text;

namespace Rimas.Application.ResponseModels
{
    public class BaseResponse
    {
        public object Result { get; set; }
        public bool Success { get; set; }
        public List<string> Messages { get; set; }
        public List<string> Errors { get; set; }
    }
}
