-- 0004: Look up one claim, with its policy and vehicle, by its public claim number.

CREATE OR ALTER PROCEDURE dbo.Claim_GetByNumber
    @ClaimNumber VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.ClaimNumber,
        c.Status,
        c.LossDate,
        c.LossLocation,
        c.Description,
        c.InjuriesReported,
        c.EstimatedAmount,
        c.SubmittedAtUtc,
        p.PolicyNumber,
        v.ModelYear,
        v.Make,
        v.Model
    FROM dbo.Claim AS c
    INNER JOIN dbo.Policy  AS p ON p.PolicyId  = c.PolicyId
    INNER JOIN dbo.Vehicle AS v ON v.VehicleId = c.VehicleId
    WHERE c.ClaimNumber = @ClaimNumber;
END;