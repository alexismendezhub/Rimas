using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Rimas.Persistence.Entities.iup;

namespace Rimas.Persistence.Data
{
    public partial class iUpContext : DbContext, IiUpContext
    {
        public iUpContext(DbContextOptions<iUpContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AspNetRole> AspNetRoles { get; set; } = null!;
        public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; } = null!;
        public virtual DbSet<AspNetUser> AspNetUsers { get; set; } = null!;
        public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; } = null!;
        public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; } = null!;
        public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; } = null!;
        public virtual DbSet<Cinq> Cinqs { get; set; } = null!;
        public virtual DbSet<Importdetail> Importdetails { get; set; } = null!;
        public virtual DbSet<Importsession> Importsessions { get; set; } = null!;
        public virtual DbSet<Orchard> Orchards { get; set; } = null!;
        public virtual DbSet<Orchardreference> Orchardreferences { get; set; } = null!;
        public virtual DbSet<Platform> Platforms { get; set; } = null!;
        public virtual DbSet<Platformmapping> Platformmappings { get; set; } = null!;
        public virtual DbSet<Stem> Stems { get; set; } = null!;
        public virtual DbSet<VCinq> VCinqs { get; set; } = null!;
        public virtual DbSet<VOrchard> VOrchards { get; set; } = null!;
        public virtual DbSet<VStem> VStems { get; set; } = null!;
        public virtual DbSet<VYoutube> VYoutubes { get; set; } = null!;
        public virtual DbSet<Youtube> Youtubes { get; set; } = null!;
        public virtual DbSet<Ytreference> Ytreferences { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AspNetRole>(entity =>
            {
                entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                    .IsUnique()
                    .HasFilter("([NormalizedName] IS NOT NULL)");

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.Property(e => e.NormalizedName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetRoleClaim>(entity =>
            {
                entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetRoleClaims)
                    .HasForeignKey(d => d.RoleId);
            });

            modelBuilder.Entity<AspNetUser>(entity =>
            {
                entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

                entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                    .IsUnique()
                    .HasFilter("([NormalizedUserName] IS NOT NULL)");

                entity.Property(e => e.Email).HasMaxLength(256);

                entity.Property(e => e.FamilyName).HasMaxLength(150);

                entity.Property(e => e.GivenName).HasMaxLength(150);

                entity.Property(e => e.NormalizedEmail).HasMaxLength(256);

                entity.Property(e => e.NormalizedUserName).HasMaxLength(256);

                entity.Property(e => e.SysCreatedBy).HasMaxLength(150);

                entity.Property(e => e.SysLastEditedBy).HasMaxLength(150);

                entity.Property(e => e.UserName).HasMaxLength(256);

                entity.HasMany(d => d.Roles)
                    .WithMany(p => p.Users)
                    .UsingEntity<Dictionary<string, object>>(
                        "AspNetUserRole",
                        l => l.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                        r => r.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                        j =>
                        {
                            j.HasKey("UserId", "RoleId");

                            j.ToTable("AspNetUserRoles");

                            j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                        });
            });

            modelBuilder.Entity<AspNetUserClaim>(entity =>
            {
                entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserClaims)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserLogin>(entity =>
            {
                entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

                entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserLogins)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserToken>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserTokens)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<Cinq>(entity =>
            {
                entity.ToTable("cinq");

                entity.Property(e => e.Id)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.AccountName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AccountingPeriodMonth)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AccountingPeriodYear)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("AssetID");

                entity.Property(e => e.AssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.DistroFeePercent).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.GrossRevenueUsd)
                    .HasColumnType("decimal(24, 6)")
                    .HasColumnName("GrossRevenueUSD");

                entity.Property(e => e.LabelName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProductType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ReleaseArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ReleaseTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RevSharePercent).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Source)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SourceMonth)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SourceYear)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TerritoryCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TypeProduct)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Units).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Upc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("UPC");

                entity.Property(e => e.YourEarnings).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.YourRevenue).HasColumnType("decimal(24, 6)");

                entity.HasOne(d => d.ImportDetails)
                    .WithMany(p => p.Cinqs)
                    .HasForeignKey(d => d.ImportDetailsId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_cinq_importdetails");
            });

            modelBuilder.Entity<Importdetail>(entity =>
            {
                entity.ToTable("importdetails");

                entity.Property(e => e.Error).HasColumnType("text");

                entity.Property(e => e.FileDate).HasColumnType("datetime");

                entity.Property(e => e.FileName)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.FullPath).IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysCreatedBy)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysCreatedOn).HasColumnType("datetime");

                entity.Property(e => e.SysLastEditedBy)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysLastEditedOn).HasColumnType("datetime");

                entity.HasOne(d => d.Platform)
                    .WithMany(p => p.Importdetails)
                    .HasForeignKey(d => d.PlatformId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_importdetails_platforms");
            });

            modelBuilder.Entity<Importsession>(entity =>
            {
                entity.ToTable("importsessions");

                entity.Property(e => e.FileName)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.FullPath)
                    .HasMaxLength(5000)
                    .IsUnicode(false);

                entity.Property(e => e.MappingsJson).IsUnicode(false);

                entity.Property(e => e.SourcesJson).IsUnicode(false);

                entity.Property(e => e.Username)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.InportDetails)
                    .WithMany(p => p.Importsessions)
                    .HasForeignKey(d => d.InportDetailsId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_importsessions_importdetails");

                entity.HasOne(d => d.Platform)
                    .WithMany(p => p.Importsessions)
                    .HasForeignKey(d => d.PlatformId)
                    .HasConstraintName("FK_importsessions_platforms");
            });

            modelBuilder.Entity<Orchard>(entity =>
            {
                entity.ToTable("orchard");

                entity.Property(e => e.Id)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ActivityPeriod)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ActualPrice).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.AdjustedTotal).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ArtistName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CloudPublishing).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Discount).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ImprintLabel)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.LabelShareNetReceipts).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ManufacturerUpc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ManufacturerUPC");

                entity.Property(e => e.MechNumAdministrativeFee).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.OrchardUpc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("OrchardUPC");

                entity.Property(e => e.Period)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.PreferredCurrency)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProductCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProductName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProjectCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Publishing).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Quantity).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Retailer)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RingtonePublishing).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.SplitRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Subaccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Territory)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Total).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.TrackArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TrackName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TrackNum)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TransType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TransTypeDescription)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.UnitPrice).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Volume)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.ImportDetails)
                    .WithMany(p => p.Orchards)
                    .HasForeignKey(d => d.ImportDetailsId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_orchard_importdetails");
            });

            modelBuilder.Entity<Orchardreference>(entity =>
            {
                entity.ToTable("orchardreference");

                entity.Property(e => e.Id)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.ArtistName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.DisplayUpc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("DisplayUPC");

                entity.Property(e => e.EffectiveRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ImprintName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.LabelName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedAssetAccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Pline)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PLine");

                entity.Property(e => e.ProductCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ReleaseDate)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ReleaseName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SubaccountName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TrackName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.ImportDetails)
                    .WithMany(p => p.Orchardreferences)
                    .HasForeignKey(d => d.ImportDetailsId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_orchardreference_importdetails");
            });

            modelBuilder.Entity<Platform>(entity =>
            {
                entity.ToTable("platforms");

                entity.Property(e => e.PlatformName)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SysCreatedBy)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysCreatedOn).HasColumnType("datetime");

                entity.Property(e => e.SysLastEditedBy)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysLastEditedOn).HasColumnType("datetime");
            });

            modelBuilder.Entity<Platformmapping>(entity =>
            {
                entity.ToTable("platformmappings");

                entity.Property(e => e.DatabaseField)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.PlatformValue)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysCreatedBy)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysCreatedOn).HasColumnType("datetime");

                entity.Property(e => e.SysLastEditedBy)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.SysLastEditedOn).HasColumnType("datetime");

                entity.HasOne(d => d.Platform)
                    .WithMany(p => p.Platformmappings)
                    .HasForeignKey(d => d.PlatformId)
                    .HasConstraintName("FK_platformmappings_platforms");
            });

            modelBuilder.Entity<Stem>(entity =>
            {
                entity.ToTable("stem");

                entity.Property(e => e.Id)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.AccountEmail)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AccountName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Artists)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ContractId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ContractStatus)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.IngestMonth)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.IngestYear)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.NetEarnings).HasColumnType("decimal(25, 6)");

                entity.Property(e => e.PayeeId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Platform)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.PlatformDetail)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ResourceId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RevenueStream)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SeedType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TerritoryCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TypeCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Upc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("UPC");

                entity.HasOne(d => d.ImportDetails)
                    .WithMany(p => p.Stems)
                    .HasForeignKey(d => d.ImportDetailsId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_stem_importdetails");
            });

            modelBuilder.Entity<VCinq>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("v_cinq");

                entity.Property(e => e.AccountName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AccountingPeriodMonth)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AccountingPeriodYear)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("AssetID");

                entity.Property(e => e.AssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.DistroFeePercent).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.FileDate)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.GrossRevenueUsd)
                    .HasColumnType("decimal(24, 6)")
                    .HasColumnName("GrossRevenueUSD");

                entity.Property(e => e.LabelName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedAssetAccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProductType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefAlbum)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefAssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefEffectiveRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.RefLabel)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ReleaseArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ReleaseTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RevSharePercent).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Source)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SourceMonth)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SourceYear)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TerritoryCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TypeProduct)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Units).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Upc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("UPC");

                entity.Property(e => e.YourEarnings).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.YourRevenue).HasColumnType("decimal(24, 6)");
            });

            modelBuilder.Entity<VOrchard>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("v_orchard");

                entity.Property(e => e.ActivityPeriod)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ActualPrice).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.AdjustedTotal).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ArtistName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CloudPublishing).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Discount).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.FileDate)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.ImprintLabel)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.LabelShareNetReceipts).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ManufacturerUpc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ManufacturerUPC");

                entity.Property(e => e.MechNumAdministrativeFee).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ModifiedAssetAccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.OrchardUpc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("OrchardUPC");

                entity.Property(e => e.Period)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.PreferredCurrency)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProductCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProductName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ProjectCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Publishing).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Quantity).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.RefArtistName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefEffectiveRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.RefImprintName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefLabelName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefPline)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("RefPLine");

                entity.Property(e => e.RefProductCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefReleaseDate)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefReleaseName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefSubaccountName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefTrackName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Retailer)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RingtonePublishing).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.SplitRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Subaccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Territory)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Total).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.TrackArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TrackName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TrackNum)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TransType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TransTypeDescription)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.UnitPrice).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Volume)
                    .HasMaxLength(255)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VStem>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("v_stem");

                entity.Property(e => e.AccountEmail)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AccountName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Artists)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ContractId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ContractStatus)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.FileDate)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.IngestMonth)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.IngestYear)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.ModifiedAssetAccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.NetEarnings).HasColumnType("decimal(25, 6)");

                entity.Property(e => e.PayeeId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Platform)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.PlatformDetail)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefAlbum)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefAssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefEffectiveRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.RefLabel)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ResourceId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RevenueStream)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SeedType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TerritoryCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.TypeCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Upc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("UPC");
            });

            modelBuilder.Entity<VYoutube>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("v_youtube");

                entity.Property(e => e.Album)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Artist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("AssetID");

                entity.Property(e => e.AssetLabels)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Country)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CustomId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CustomID");

                entity.Property(e => e.FileDate)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.Label)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedAssetAccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Month)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.PartnerRevenue).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.RefAlbum)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefArtist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefAssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RefEffectiveRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.RefLabel)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ReportSource)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Upc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("UPC");

                entity.Property(e => e.YouTubeRevenueSplit).HasColumnType("decimal(24, 6)");
            });

            modelBuilder.Entity<Youtube>(entity =>
            {
                entity.ToTable("youtube");

                entity.Property(e => e.Id)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Album)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Artist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("AssetID");

                entity.Property(e => e.AssetLabels)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetType)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Country)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CustomId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CustomID");

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.Label)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Month)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.PartnerRevenue).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.ReportSource)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Upc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("UPC");

                entity.Property(e => e.YouTubeRevenueSplit).HasColumnType("decimal(24, 6)");

                entity.HasOne(d => d.ImportDetails)
                    .WithMany(p => p.Youtubes)
                    .HasForeignKey(d => d.ImportDetailsId)
                    .HasConstraintName("FK_youtube_importdetails");
            });

            modelBuilder.Entity<Ytreference>(entity =>
            {
                entity.ToTable("ytreference");

                entity.Property(e => e.Id)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Album)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Artist)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.AssetId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("AssetID");

                entity.Property(e => e.AssetTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CustomId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CustomID");

                entity.Property(e => e.EffectiveRate).HasColumnType("decimal(24, 6)");

                entity.Property(e => e.Isrc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ISRC");

                entity.Property(e => e.Label)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedAssetAccount)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Upc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("UPC");

                entity.HasOne(d => d.ImportDetails)
                    .WithMany(p => p.Ytreferences)
                    .HasForeignKey(d => d.ImportDetailsId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ytreference_importdetails");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
