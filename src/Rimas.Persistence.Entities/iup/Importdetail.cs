using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class Importdetail
    {
        public Importdetail()
        {
            Cinqs = new HashSet<Cinq>();
            Importsessions = new HashSet<Importsession>();
            Orchardreferences = new HashSet<Orchardreference>();
            Orchards = new HashSet<Orchard>();
            Stems = new HashSet<Stem>();
            Youtubes = new HashSet<Youtube>();
            Ytreferences = new HashSet<Ytreference>();
        }

        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public int PlatformId { get; set; }
        public DateTime SysCreatedOn { get; set; }
        public string SysCreatedBy { get; set; } = null!;
        public string? SysLastEditedBy { get; set; }
        public DateTime? SysLastEditedOn { get; set; }
        public string? FullPath { get; set; }
        public int? RecordsCount { get; set; }
        public int? ProcessedRecordsCount { get; set; }
        public string? Error { get; set; }
        public string? Status { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? UploadCount { get; set; }
        public DateTime? FileDate { get; set; }

        public virtual Platform Platform { get; set; } = null!;
        public virtual ICollection<Cinq> Cinqs { get; set; }
        public virtual ICollection<Importsession> Importsessions { get; set; }
        public virtual ICollection<Orchardreference> Orchardreferences { get; set; }
        public virtual ICollection<Orchard> Orchards { get; set; }
        public virtual ICollection<Stem> Stems { get; set; }
        public virtual ICollection<Youtube> Youtubes { get; set; }
        public virtual ICollection<Ytreference> Ytreferences { get; set; }
    }
}
