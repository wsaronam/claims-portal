namespace ClaimsPortal.Application.Claims;




/// <summary>Everything needed to file a new auto claim.</summary>
public sealed record FileClaimCommand(
    int PolicyId,
    int VehicleId,
    DateOnly LossDate,
    string LossLocation,
    string Description,
    bool InjuriesReported,
    decimal? EstimatedAmount);