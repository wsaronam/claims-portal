using ClaimsPortal.Domain.Claims;

namespace ClaimsPortal.Application.Claims;




/// <summary>
/// Saves and loads claims. Application only knows this interface;
/// the SQL Server version lives in Infrastructure.
/// </summary>
public interface IClaimRepository
{
    Task<FiledClaim> FileAsync(FileClaimCommand command, CancellationToken cancellationToken);

    /// <summary>Returns the claim, or null if no claim has that number.</summary>
    Task<ClaimDetails?> GetByNumberAsync(ClaimNumber claimNumber, CancellationToken cancellationToken);
}