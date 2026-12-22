-- 0002: Claims, and a sequence that hands out claim numbers safely.

-- "Take a number" counter. MAXVALUE matches the 6 digits in ClaimNumber (AUT-2026-000123).
-- NO CYCLE means it errors out instead of silently starting over at 1.
CREATE SEQUENCE dbo.ClaimNumberSequence
    AS INT
    START WITH 1
    INCREMENT BY 1
    MAXVALUE 999999
    NO CYCLE;

CREATE TABLE dbo.Claim
(
    ClaimId           INT IDENTITY(1,1) NOT NULL,
    ClaimNumber       VARCHAR(20)       NOT NULL,
    PolicyId          INT               NOT NULL,
    VehicleId         INT               NOT NULL,
    Status            TINYINT           NOT NULL,
    LossDate          DATE              NOT NULL,
    LossLocation      NVARCHAR(200)     NOT NULL,
    Description       NVARCHAR(2000)    NOT NULL,
    InjuriesReported  BIT               NOT NULL CONSTRAINT DF_Claim_InjuriesReported DEFAULT 0,
    EstimatedAmount   DECIMAL(12,2)     NULL,
    SubmittedAtUtc    DATETIME2(0)      NOT NULL CONSTRAINT DF_Claim_SubmittedAtUtc DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc      DATETIME2(0)      NOT NULL CONSTRAINT DF_Claim_UpdatedAtUtc DEFAULT SYSUTCDATETIME(),
    RowVersion        ROWVERSION        NOT NULL,

    CONSTRAINT PK_Claim PRIMARY KEY (ClaimId),
    CONSTRAINT UQ_Claim_ClaimNumber UNIQUE (ClaimNumber),
    CONSTRAINT FK_Claim_Policy FOREIGN KEY (PolicyId) REFERENCES dbo.Policy (PolicyId),
    CONSTRAINT FK_Claim_Vehicle FOREIGN KEY (VehicleId) REFERENCES dbo.Vehicle (VehicleId),
    -- Must match the numbers in the C# ClaimStatus enum (Draft = 0 ... Closed = 5).
    CONSTRAINT CK_Claim_Status CHECK (Status BETWEEN 0 AND 5),
    CONSTRAINT CK_Claim_EstimatedAmount CHECK (EstimatedAmount IS NULL OR EstimatedAmount >= 0)
);

-- "Show me all claims on this policy"
CREATE INDEX IX_Claim_PolicyId ON dbo.Claim (PolicyId);

-- The adjuster's work queue: "oldest Submitted claims first"
CREATE INDEX IX_Claim_Status_SubmittedAtUtc ON dbo.Claim (Status, SubmittedAtUtc);