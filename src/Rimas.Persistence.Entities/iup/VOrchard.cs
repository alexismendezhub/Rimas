using System;
using System.Collections.Generic;

namespace Rimas.Persistence.Entities.iup
{
    public partial class VOrchard
    {
        public string? ModifiedAssetAccount { get; set; }
        public string? Period { get; set; }
        public string? ActivityPeriod { get; set; }
        public string? Retailer { get; set; }
        public string? Territory { get; set; }
        public string? OrchardUpc { get; set; }
        public string? ManufacturerUpc { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProductCode { get; set; }
        public string? Subaccount { get; set; }
        public string? ImprintLabel { get; set; }
        public string? ArtistName { get; set; }
        public string? ProductName { get; set; }
        public string? TrackName { get; set; }
        public string? TrackArtist { get; set; }
        public string? Isrc { get; set; }
        public string? Volume { get; set; }
        public string? TrackNum { get; set; }
        public string? TransType { get; set; }
        public string? TransTypeDescription { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Discount { get; set; }
        public decimal? ActualPrice { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Total { get; set; }
        public decimal? AdjustedTotal { get; set; }
        public decimal? SplitRate { get; set; }
        public decimal? LabelShareNetReceipts { get; set; }
        public decimal? RingtonePublishing { get; set; }
        public decimal? CloudPublishing { get; set; }
        public decimal? Publishing { get; set; }
        public decimal? MechNumAdministrativeFee { get; set; }
        public string? PreferredCurrency { get; set; }
        public string? FileDate { get; set; }
        public string? RefLabelName { get; set; }
        public string? RefSubaccountName { get; set; }
        public string? RefImprintName { get; set; }
        public string? RefPline { get; set; }
        public string? RefReleaseName { get; set; }
        public string? RefReleaseDate { get; set; }
        public string? RefArtistName { get; set; }
        public string? RefTrackName { get; set; }
        public string? RefProductCode { get; set; }
        public decimal? RefEffectiveRate { get; set; }
    }
}
