using ClaimsPortal.Domain.Claims;

namespace ClaimsPortal.Application.Claims;




/// <summary>A claim as shown on the details page.</summary>
public sealed record ClaimDetails(
    ClaimNumber ClaimNumber,
    ClaimStatus Status,
    DateOnly LossDate,
    string LossLocation,
    string Description,
    bool InjuriesReported,
    decimal? EstimatedAmount,
    DateTime SubmittedAtUtc,
    string PolicyNumber,
    string Vehicle);