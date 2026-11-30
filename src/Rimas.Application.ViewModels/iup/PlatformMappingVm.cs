using Rimas.Application.ViewModels.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.ViewModels.iup
{
    public partial class PlatformMappingVm : BaseViewModel
    {
        public PlatformMappingVm()
        {

        }

        public string Id { get; set; }
        public string PlatformId { get; set; }
        public string PlatformValue { get; set; }
        public string DatabaseField { get; set; }
        public bool? Active { get; set; }
        public string? SysCreatedBy { get; set; }
        public DateTime? SysCreatedOn { get; set; }
        public string? SysLastEditedBy { get; set; }
        public DateTime? SysLastEditedOn { get; set; }
    }
}
