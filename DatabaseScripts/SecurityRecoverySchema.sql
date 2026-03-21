-- Security Recovery Schema
-- Adds Admin recovery question fields and Staff password reset requests table.

IF COL_LENGTH('dbo.Users', 'SecurityQuestion') IS NULL
    ALTER TABLE dbo.Users ADD SecurityQuestion NVARCHAR(200) NULL;

IF COL_LENGTH('dbo.Users', 'SecurityAnswerHash') IS NULL
    ALTER TABLE dbo.Users ADD SecurityAnswerHash NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.Users', 'MustChangePassword') IS NULL
BEGIN
    ALTER TABLE dbo.Users ADD MustChangePassword BIT NOT NULL CONSTRAINT DF_Users_MustChangePassword DEFAULT(0);
END

IF OBJECT_ID('dbo.PasswordResetRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PasswordResetRequests
    (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId INT NOT NULL,
        RequestedAt DATETIME2 NOT NULL CONSTRAINT DF_PasswordResetRequests_RequestedAt DEFAULT (SYSUTCDATETIME()),
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_PasswordResetRequests_Status DEFAULT ('Pending'),
        ApprovedByUserId INT NULL,
        ApprovedAt DATETIME2 NULL
    );

    CREATE INDEX IX_PasswordResetRequests_Status ON dbo.PasswordResetRequests(Status);
    CREATE INDEX IX_PasswordResetRequests_UserId ON dbo.PasswordResetRequests(UserId);
END
