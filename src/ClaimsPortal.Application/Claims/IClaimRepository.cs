namespace ClaimsPortal.Application.Claims;




/// <summary>
/// Saves and loads claims. Application only knows this interface;
/// the SQL Server version lives in Infrastructure.
/// </summary>
public interface IClaimRepository
{
    Task<FiledClaim> FileAsync(FileClaimCommand command, CancellationToken cancellationToken);
}