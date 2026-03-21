using Microsoft.Data.SqlClient;
using System;

namespace ChurchMS1.Repositories
{
    /// <summary>
    /// Lightweight schema bootstrap for security-recovery features.
    /// Keeps older .bak files working without requiring manual migrations.
    /// </summary>
    public static class DbSchema
    {
        public static void EnsureSecurityRecoverySchema()
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            // NOTE: Keep this idempotent (safe to run multiple times).
            const string sql = @"
            -- Users table columns
            IF COL_LENGTH('dbo.Users', 'SecurityQuestion') IS NULL
                ALTER TABLE dbo.Users ADD SecurityQuestion NVARCHAR(200) NULL;

            IF COL_LENGTH('dbo.Users', 'SecurityAnswerHash') IS NULL
                ALTER TABLE dbo.Users ADD SecurityAnswerHash NVARCHAR(500) NULL;

            IF COL_LENGTH('dbo.Users', 'MustChangePassword') IS NULL
            BEGIN
                ALTER TABLE dbo.Users ADD MustChangePassword BIT NOT NULL CONSTRAINT DF_Users_MustChangePassword DEFAULT(0);
            END

            -- Password reset requests table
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


            -- Staff-assisted customer feedback table
            IF OBJECT_ID('dbo.ClientFeedback', 'U') IS NULL
            BEGIN
                CREATE TABLE dbo.ClientFeedback
                (
                    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    ClientId INT NOT NULL,
                    BookingId INT NULL,
                    Rating INT NOT NULL CONSTRAINT DF_ClientFeedback_Rating DEFAULT(5),
                    Comment NVARCHAR(1000) NOT NULL CONSTRAINT DF_ClientFeedback_Comment DEFAULT(''),
                    FeedbackChannel NVARCHAR(50) NOT NULL CONSTRAINT DF_ClientFeedback_Channel DEFAULT('In Person'),
                    FollowUpNeeded BIT NOT NULL CONSTRAINT DF_ClientFeedback_FollowUp DEFAULT(0),
                    IsFollowUpResolved BIT NOT NULL CONSTRAINT DF_ClientFeedback_IsResolved DEFAULT(0),
                    ResolvedByUserId INT NULL,
                    ResolvedAt DATETIME2 NULL,
                    RecordedByUserId INT NOT NULL,
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ClientFeedback_CreatedAt DEFAULT (SYSUTCDATETIME())
                );

                CREATE INDEX IX_ClientFeedback_ClientId ON dbo.ClientFeedback(ClientId);
                CREATE INDEX IX_ClientFeedback_BookingId ON dbo.ClientFeedback(BookingId);
                CREATE INDEX IX_ClientFeedback_CreatedAt ON dbo.ClientFeedback(CreatedAt DESC);
            END
            ELSE
            BEGIN
                IF COL_LENGTH('dbo.ClientFeedback', 'ClientId') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD ClientId INT NOT NULL CONSTRAINT DF_ClientFeedback_ClientId DEFAULT(0);

                IF COL_LENGTH('dbo.ClientFeedback', 'BookingId') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD BookingId INT NULL;

                IF COL_LENGTH('dbo.ClientFeedback', 'Rating') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD Rating INT NOT NULL CONSTRAINT DF_ClientFeedback_Rating_Mig DEFAULT(5);

                IF COL_LENGTH('dbo.ClientFeedback', 'Comment') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD Comment NVARCHAR(1000) NOT NULL CONSTRAINT DF_ClientFeedback_Comment_Mig DEFAULT('');

                IF COL_LENGTH('dbo.ClientFeedback', 'FeedbackChannel') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD FeedbackChannel NVARCHAR(50) NOT NULL CONSTRAINT DF_ClientFeedback_Channel_Mig DEFAULT('In Person');

                IF COL_LENGTH('dbo.ClientFeedback', 'FollowUpNeeded') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD FollowUpNeeded BIT NOT NULL CONSTRAINT DF_ClientFeedback_FollowUp_Mig DEFAULT(0);

                IF COL_LENGTH('dbo.ClientFeedback', 'IsFollowUpResolved') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD IsFollowUpResolved BIT NOT NULL CONSTRAINT DF_ClientFeedback_IsResolved_Mig DEFAULT(0);

                IF COL_LENGTH('dbo.ClientFeedback', 'ResolvedByUserId') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD ResolvedByUserId INT NULL;

                IF COL_LENGTH('dbo.ClientFeedback', 'ResolvedAt') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD ResolvedAt DATETIME2 NULL;

                IF COL_LENGTH('dbo.ClientFeedback', 'RecordedByUserId') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD RecordedByUserId INT NOT NULL CONSTRAINT DF_ClientFeedback_RecordedBy_Mig DEFAULT(0);

                IF COL_LENGTH('dbo.ClientFeedback', 'CreatedAt') IS NULL
                    ALTER TABLE dbo.ClientFeedback ADD CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ClientFeedback_CreatedAt_Mig DEFAULT (SYSUTCDATETIME());
            END


            -- Admin audit trail table
            IF OBJECT_ID('dbo.AuditLogs', 'U') IS NULL
            BEGIN
                CREATE TABLE dbo.AuditLogs
                (
                    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    UserId INT NULL,
                    UserDisplayName NVARCHAR(150) NOT NULL CONSTRAINT DF_AuditLogs_UserDisplayName DEFAULT('System'),
                    Action NVARCHAR(80) NOT NULL,
                    EntityType NVARCHAR(80) NOT NULL,
                    EntityId INT NULL,
                    EntityName NVARCHAR(200) NOT NULL CONSTRAINT DF_AuditLogs_EntityName DEFAULT(''),
                    Details NVARCHAR(2000) NOT NULL CONSTRAINT DF_AuditLogs_Details DEFAULT(''),
                    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AuditLogs_CreatedAt DEFAULT (SYSUTCDATETIME())
                );

                CREATE INDEX IX_AuditLogs_CreatedAt ON dbo.AuditLogs(CreatedAt DESC);
                CREATE INDEX IX_AuditLogs_Action ON dbo.AuditLogs(Action);
                CREATE INDEX IX_AuditLogs_EntityType ON dbo.AuditLogs(EntityType);
            END
            ELSE
            BEGIN
                IF COL_LENGTH('dbo.AuditLogs', 'UserId') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD UserId INT NULL;

                IF COL_LENGTH('dbo.AuditLogs', 'UserDisplayName') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD UserDisplayName NVARCHAR(150) NOT NULL CONSTRAINT DF_AuditLogs_UserDisplayName_Mig DEFAULT('System');

                IF COL_LENGTH('dbo.AuditLogs', 'Action') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD Action NVARCHAR(80) NOT NULL CONSTRAINT DF_AuditLogs_Action_Mig DEFAULT('Update');

                IF COL_LENGTH('dbo.AuditLogs', 'EntityType') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD EntityType NVARCHAR(80) NOT NULL CONSTRAINT DF_AuditLogs_EntityType_Mig DEFAULT('General');

                IF COL_LENGTH('dbo.AuditLogs', 'EntityId') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD EntityId INT NULL;

                IF COL_LENGTH('dbo.AuditLogs', 'EntityName') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD EntityName NVARCHAR(200) NOT NULL CONSTRAINT DF_AuditLogs_EntityName_Mig DEFAULT('');

                IF COL_LENGTH('dbo.AuditLogs', 'Details') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD Details NVARCHAR(2000) NOT NULL CONSTRAINT DF_AuditLogs_Details_Mig DEFAULT('');

                IF COL_LENGTH('dbo.AuditLogs', 'CreatedAt') IS NULL
                    ALTER TABLE dbo.AuditLogs ADD CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AuditLogs_CreatedAt_Mig DEFAULT (SYSUTCDATETIME());
            END

            ";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandTimeout = 30;
            cmd.ExecuteNonQuery();
        }
    }
}
