using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class VCinq
    {
        public string? ModifiedAssetAccount { get; set; }
        public string? AccountName { get; set; }
        public string? Source { get; set; }
        public string? SourceYear { get; set; }
        public string? SourceMonth { get; set; }
        public string? AccountingPeriodYear { get; set; }
        public string? AccountingPeriodMonth { get; set; }
        public string? TerritoryCode { get; set; }
        public string? ProductType { get; set; }
        public string? LabelName { get; set; }
        public string? Upc { get; set; }
        public string? TypeProduct { get; set; }
        public string? ReleaseTitle { get; set; }
        public string? ReleaseArtist { get; set; }
        public string? AssetId { get; set; }
        public string? AssetType { get; set; }
        public string? AssetArtist { get; set; }
        public string? AssetTitle { get; set; }
        public decimal? Units { get; set; }
        public decimal? GrossRevenueUsd { get; set; }
        public decimal? DistroFeePercent { get; set; }
        public decimal? YourRevenue { get; set; }
        public decimal? RevSharePercent { get; set; }
        public decimal? YourEarnings { get; set; }
        public string? FileDate { get; set; }
        public string? RefAssetTitle { get; set; }
        public string? RefArtist { get; set; }
        public string? RefAlbum { get; set; }
        public string? RefLabel { get; set; }
        public decimal? RefEffectiveRate { get; set; }
    }
}
