using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class Orchardreference
    {
        public string Id { get; set; } = null!;
        public int? ImportDetailsId { get; set; }
        public string? LabelName { get; set; }
        public string? ModifiedAssetAccount { get; set; }
        public string? SubaccountName { get; set; }
        public string? ImprintName { get; set; }
        public string? Pline { get; set; }
        public string? DisplayUpc { get; set; }
        public string? ReleaseName { get; set; }
        public string? ReleaseDate { get; set; }
        public string? ArtistName { get; set; }
        public string? Isrc { get; set; }
        public string? TrackName { get; set; }
        public string? ProductCode { get; set; }
        public decimal? EffectiveRate { get; set; }

        public virtual Importdetail? ImportDetails { get; set; }
    }
}
