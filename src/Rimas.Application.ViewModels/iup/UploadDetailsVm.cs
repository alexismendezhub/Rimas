using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rimas.Application.ViewModels.iup
{
    public class UploadDetailsVm
    {
        public UploadDetailsVm()
        {
            Mappings = new List<ColumnMappingVm>();
            Sources = new List<SelectListItem>();
        }
        public int Id { get; set; }
        public string FileName { get; set; }
        public List<ColumnMappingVm> Mappings { get; set; }
        public List<SelectListItem> Sources { get; set; }
    }

    public class ColumnMappingVm
    {
        public string DestinationColumnText { get; set; }
        public string DestinationColumn { get; set; }
        public string? SourceColumnText { get; set; }
        public string? SourceColumn { get; set; }

    }
}
