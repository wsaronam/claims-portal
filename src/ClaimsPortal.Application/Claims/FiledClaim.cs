using ClaimsPortal.Domain.Claims;

namespace ClaimsPortal.Application.Claims;




/// <summary>What we get back after a claim is filed.</summary>
public sealed record FiledClaim(int ClaimId, ClaimNumber ClaimNumber);