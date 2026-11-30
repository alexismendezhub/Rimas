using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.InputModels.iup
{
    public class UploadDetailsVm
    {
        public UploadDetailsVm()
        {
            
        }
        public string Id { get; set; }
        public string PlatformId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }

    }
    
}
