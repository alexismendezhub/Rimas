using System;
using System.Collections.Generic;

namespace Rimas.Application.ViewModels.iup
{
    public partial class ImportdetailVm
    {
        public string Id { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string PlatformId { get; set; } = null!;
        public DateTime SysCreatedOn { get; set; }
        public string SysCreatedBy { get; set; } = null!;
        public string? SysLastEditedBy { get; set; }
        public DateTime? SysLastEditedOn { get; set; }
        public string? FullPath { get; set; }
        public int? RecordsCount { get; set; }
        public int? ProcessedRecordsCount { get; set; }
        public int? UploadCount { get; set; }
        public string? Error { get; set; }
        public string? Status { get; set; }
    }
}
