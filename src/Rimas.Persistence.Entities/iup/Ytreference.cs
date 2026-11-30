using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class Ytreference
    {
        public string Id { get; set; } = null!;
        public int? ImportDetailsId { get; set; }
        public string? CustomId { get; set; }
        public string? Isrc { get; set; }
        public string? Upc { get; set; }
        public string? AssetId { get; set; }
        public string? ModifiedAssetAccount { get; set; }
        public string? AssetTitle { get; set; }
        public string? Artist { get; set; }
        public string? Album { get; set; }
        public string? Label { get; set; }
        public decimal? EffectiveRate { get; set; }

        public virtual Importdetail? ImportDetails { get; set; }
    }
}
