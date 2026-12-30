using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPortal.Infrastructure.Identity;




/// <summary>
/// Entity Framework context used ONLY for ASP.NET Core Identity (users, roles, logins).
/// All claims data still goes through stored procedures and Dapper.
/// </summary>
public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public const string Schema = "auth";

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Keep login tables in their own "auth" schema, separate from business tables in "dbo".
        builder.HasDefaultSchema(Schema);
    }
}