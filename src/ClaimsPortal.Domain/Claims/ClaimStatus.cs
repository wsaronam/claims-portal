namespace ClaimsPortal.Domain.Claims;




/// <summary>
/// The stages an auto insurance claim moves through.
/// </summary>
public enum ClaimStatus
{
    Draft = 0,
    Submitted = 1,
    UnderReview = 2,
    Approved = 3,
    Denied = 4,
    Closed = 5,
}