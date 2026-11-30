using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class Platform
    {
        public Platform()
        {
            Importdetails = new HashSet<Importdetail>();
            Importsessions = new HashSet<Importsession>();
            Platformmappings = new HashSet<Platformmapping>();
        }

        public int Id { get; set; }
        public string PlatformName { get; set; } = null!;
        public bool Active { get; set; }
        public string SysCreatedBy { get; set; } = null!;
        public DateTime SysCreatedOn { get; set; }
        public string? SysLastEditedBy { get; set; }
        public DateTime? SysLastEditedOn { get; set; }

        public virtual ICollection<Importdetail> Importdetails { get; set; }
        public virtual ICollection<Importsession> Importsessions { get; set; }
        public virtual ICollection<Platformmapping> Platformmappings { get; set; }
    }
}
