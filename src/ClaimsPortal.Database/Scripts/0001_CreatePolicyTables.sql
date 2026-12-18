-- 0001: The people we insure, their policies, and the vehicles on each policy.

CREATE TABLE dbo.Policyholder
(
    PolicyholderId  INT IDENTITY(1,1) NOT NULL,
    FirstName       NVARCHAR(100)     NOT NULL,
    LastName        NVARCHAR(100)     NOT NULL,
    Email           NVARCHAR(256)     NOT NULL,
    Phone           VARCHAR(20)       NULL,
    CreatedAtUtc    DATETIME2(0)      NOT NULL CONSTRAINT DF_Policyholder_CreatedAtUtc DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Policyholder PRIMARY KEY (PolicyholderId),
    CONSTRAINT UQ_Policyholder_Email UNIQUE (Email)
);

CREATE TABLE dbo.Policy
(
    PolicyId        INT IDENTITY(1,1) NOT NULL,
    PolicyNumber    VARCHAR(20)       NOT NULL,
    PolicyholderId  INT               NOT NULL,
    EffectiveDate   DATE              NOT NULL,
    ExpirationDate  DATE              NOT NULL,
    Deductible      DECIMAL(10,2)     NOT NULL,
    CreatedAtUtc    DATETIME2(0)      NOT NULL CONSTRAINT DF_Policy_CreatedAtUtc DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Policy PRIMARY KEY (PolicyId),
    CONSTRAINT UQ_Policy_PolicyNumber UNIQUE (PolicyNumber),
    CONSTRAINT FK_Policy_Policyholder FOREIGN KEY (PolicyholderId) REFERENCES dbo.Policyholder (PolicyholderId),
    CONSTRAINT CK_Policy_Dates CHECK (ExpirationDate > EffectiveDate),
    CONSTRAINT CK_Policy_Deductible CHECK (Deductible >= 0)
);

CREATE INDEX IX_Policy_PolicyholderId ON dbo.Policy (PolicyholderId);

CREATE TABLE dbo.Vehicle
(
    VehicleId   INT IDENTITY(1,1) NOT NULL,
    PolicyId    INT               NOT NULL,
    Vin         CHAR(17)          NOT NULL,
    ModelYear   SMALLINT          NOT NULL,
    Make        NVARCHAR(50)      NOT NULL,
    Model       NVARCHAR(50)      NOT NULL,

    CONSTRAINT PK_Vehicle PRIMARY KEY (VehicleId),
    CONSTRAINT FK_Vehicle_Policy FOREIGN KEY (PolicyId) REFERENCES dbo.Policy (PolicyId),
    CONSTRAINT UQ_Vehicle_Policy_Vin UNIQUE (PolicyId, Vin),
    CONSTRAINT CK_Vehicle_ModelYear CHECK (ModelYear BETWEEN 1900 AND 2100)
);