using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class Platformmapping
    {
        public int Id { get; set; }
        public int PlatformId { get; set; }
        public string PlatformValue { get; set; } = null!;
        public string DatabaseField { get; set; } = null!;
        public string SysCreatedBy { get; set; } = null!;
        public DateTime SysCreatedOn { get; set; }
        public string? SysLastEditedBy { get; set; }
        public DateTime? SysLastEditedOn { get; set; }
        public bool Active { get; set; }

        public virtual Platform Platform { get; set; } = null!;
    }
}
