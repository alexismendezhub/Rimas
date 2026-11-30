using Microsoft.EntityFrameworkCore;
using Rimas.Persistence.Entities.iup;

namespace Rimas.Persistence.Data
{
    public interface IiUpContext
    {
        DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }
        DbSet<AspNetRole> AspNetRoles { get; set; }
        DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }
        DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }
        DbSet<AspNetUser> AspNetUsers { get; set; }
        DbSet<AspNetUserToken> AspNetUserTokens { get; set; }
        DbSet<Cinq> Cinqs { get; set; }
        DbSet<Importdetail> Importdetails { get; set; }
        DbSet<Importsession> Importsessions { get; set; }
        DbSet<Orchardreference> Orchardreferences { get; set; }
        DbSet<Orchard> Orchards { get; set; }
        DbSet<Platformmapping> Platformmappings { get; set; }
        DbSet<Platform> Platforms { get; set; }
        DbSet<Stem> Stems { get; set; }
        DbSet<Youtube> Youtubes { get; set; }
        DbSet<Ytreference> Ytreferences { get; set; }
    }
}