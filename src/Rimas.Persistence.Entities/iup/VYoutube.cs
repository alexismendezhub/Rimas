using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class VYoutube
    {
        public string? ModifiedAssetAccount { get; set; }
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
        public string? FileDate { get; set; }
        public string? RefAssetTitle { get; set; }
        public string? RefArtist { get; set; }
        public string? RefAlbum { get; set; }
        public string? RefLabel { get; set; }
        public decimal? RefEffectiveRate { get; set; }
    }
}
