using System.ComponentModel.DataAnnotations;

namespace ClaimsPortal.Infrastructure.Persistence;




/// <summary>
/// Settings the app needs to reach SQL Server.
/// The real value comes from user secrets, environment variables or Azure Key Vault,
/// never from a file committed to GitHub.
/// </summary>
public sealed class DatabaseOptions
{
    public const string ConnectionStringName = "ClaimsDb";


    [Required(AllowEmptyStrings = false, ErrorMessage = "ConnectionStrings:ClaimsDb is missing. Set it with dotnet user-secrets (see README).")]
    public string ConnectionString { get; set; } = string.Empty;
}