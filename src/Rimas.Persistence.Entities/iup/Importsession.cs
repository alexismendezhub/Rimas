using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class Importsession
    {
        public int Id { get; set; }
        public string? MappingsJson { get; set; }
        public string? SourcesJson { get; set; }
        public int? InportDetailsId { get; set; }
        public string? FileName { get; set; }
        public string? Username { get; set; }
        public string? FullPath { get; set; }
        public int? PlatformId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }

        public virtual Importdetail? InportDetails { get; set; }
        public virtual Platform? Platform { get; set; }
    }
}
