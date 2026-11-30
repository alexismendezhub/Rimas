using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class VStem
    {
        public string? ModifiedAssetAccount { get; set; }
        public string? IngestYear { get; set; }
        public string? IngestMonth { get; set; }
        public string? PayeeId { get; set; }
        public string? AccountEmail { get; set; }
        public string? AccountName { get; set; }
        public string? TypeCode { get; set; }
        public string? ResourceId { get; set; }
        public string? Upc { get; set; }
        public string? Isrc { get; set; }
        public string? SeedType { get; set; }
        public string? ContractStatus { get; set; }
        public string? Title { get; set; }
        public string? Artists { get; set; }
        public string? ContractId { get; set; }
        public string? TerritoryCode { get; set; }
        public int? ReportYear { get; set; }
        public int? ReportMonth { get; set; }
        public string? RevenueStream { get; set; }
        public string? Platform { get; set; }
        public string? PlatformDetail { get; set; }
        public int? Downloads { get; set; }
        public int? Views { get; set; }
        public int? Percentage { get; set; }
        public decimal? NetEarnings { get; set; }
        public string? FileDate { get; set; }
        public string? RefAssetTitle { get; set; }
        public string? RefArtist { get; set; }
        public string? RefAlbum { get; set; }
        public string? RefLabel { get; set; }
        public decimal? RefEffectiveRate { get; set; }
    }
}
