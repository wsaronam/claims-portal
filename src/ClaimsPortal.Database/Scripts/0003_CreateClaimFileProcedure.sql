-- 0003: Stored procedure that files a new auto claim.

CREATE OR ALTER PROCEDURE dbo.Claim_File
    @PolicyId          INT,
    @VehicleId         INT,
    @LossDate          DATE,
    @LossLocation      NVARCHAR(200),
    @Description       NVARCHAR(2000),
    @InjuriesReported  BIT,
    @EstimatedAmount   DECIMAL(12,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Business rules. The app checks these too, but the database is the last line of defense.
    IF NOT EXISTS (SELECT 1 FROM dbo.Vehicle WHERE VehicleId = @VehicleId AND PolicyId = @PolicyId)
        THROW 50001, 'The vehicle is not on this policy.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Policy
                   WHERE PolicyId = @PolicyId
                     AND @LossDate >= EffectiveDate
                     AND @LossDate <  ExpirationDate)
        THROW 50002, 'The policy was not active on the loss date.', 1;

    IF @LossDate > CAST(SYSUTCDATETIME() AS DATE)
        THROW 50003, 'The loss date cannot be in the future.', 1;

    -- Take the next number and format it like AUT-2026-000123.
    DECLARE @Sequence INT;
    SET @Sequence = NEXT VALUE FOR dbo.ClaimNumberSequence;

    DECLARE @ClaimNumber VARCHAR(20) =
        CONCAT('AUT-', YEAR(SYSUTCDATETIME()), '-', RIGHT(CONCAT('000000', @Sequence), 6));

    INSERT INTO dbo.Claim
        (ClaimNumber, PolicyId, VehicleId, Status, LossDate, LossLocation, Description, InjuriesReported, EstimatedAmount)
    OUTPUT inserted.ClaimId, inserted.ClaimNumber
    VALUES
        (@ClaimNumber, @PolicyId, @VehicleId, 1 /* Submitted */, @LossDate, @LossLocation, @Description, @InjuriesReported, @EstimatedAmount);
END;