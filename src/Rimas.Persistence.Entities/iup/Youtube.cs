using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class Youtube
    {
        public string Id { get; set; } = null!;
        public int ImportDetailsId { get; set; }
        public string? ReportSource { get; set; }
        public string? Month { get; set; }
        public string? Country { get; set; }
        public string? AssetId { get; set; }
        public string? AssetLabels { get; set; }
        public string? AssetTitle { get; set; }
        public string? AssetType { get; set; }
        public string? CustomId { get; set; }
        public string? Isrc { get; set; }
        public string? Upc { get; set; }
        public string? Artist { get; set; }
        public string? Album { get; set; }
        public string? Label { get; set; }
        public decimal? YouTubeRevenueSplit { get; set; }
        public int? OwnedViews { get; set; }
        public decimal? PartnerRevenue { get; set; }

        public virtual Importdetail ImportDetails { get; set; } = null!;
    }
}
