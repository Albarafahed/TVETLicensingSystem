/* =====================================================================
   TVETLicensingDB - v2 schema (SQL Server 2016 SP1+)
   Clean build. Run on a server where the database does not exist yet,
   then run TVETLicensingDB_Seed.sql.
   ===================================================================== */

SET NOCOUNT ON;
GO

IF DB_ID(N'TVETLicensingDB') IS NULL
    CREATE DATABASE TVETLicensingDB;
GO

USE TVETLicensingDB;
GO

-- =====================================================================
-- 1. Security & Audit
-- =====================================================================
CREATE TABLE dbo.Users
(
    UserId               INT            IDENTITY(1,1) NOT NULL,
    FullName             NVARCHAR(150)  NOT NULL,
    Username             NVARCHAR(50)   NOT NULL,
    Email                NVARCHAR(150)  NOT NULL,
    PasswordHash         NVARCHAR(255)  NOT NULL,
    Role                 NVARCHAR(20)   NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'Staff',
    IsActive             BIT            NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
    IsDeleted            BIT            NOT NULL CONSTRAINT DF_Users_IsDeleted DEFAULT 0,
    FailedLoginCount     INT            NOT NULL CONSTRAINT DF_Users_FailedLoginCount DEFAULT 0,
    LockoutEndUtc        DATETIME2(3)   NULL,
    LastLoginAtUtc       DATETIME2(3)   NULL,
    PasswordChangedAtUtc DATETIME2(3)   NULL,
    CreatedAtUtc         DATETIME2(3)   NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc         DATETIME2(3)   NULL,
    RowVersion           ROWVERSION,
    CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Staff', N'Viewer'))
);
GO

CREATE TABLE dbo.RefreshTokens
(
    RefreshTokenId      INT           IDENTITY(1,1) NOT NULL,
    UserId              INT           NOT NULL,
    TokenHash           NVARCHAR(128) NOT NULL,
    ExpiresAtUtc        DATETIME2(3)  NOT NULL,
    CreatedAtUtc        DATETIME2(3)  NOT NULL CONSTRAINT DF_RefreshTokens_CreatedAt DEFAULT SYSUTCDATETIME(),
    RevokedAtUtc        DATETIME2(3)  NULL,
    ReplacedByTokenHash NVARCHAR(128) NULL,
    IpAddress           NVARCHAR(45)  NULL,
    UserAgent           NVARCHAR(250) NULL,
    CONSTRAINT PK_RefreshTokens PRIMARY KEY CLUSTERED (RefreshTokenId),
    CONSTRAINT UQ_RefreshTokens_TokenHash UNIQUE (TokenHash),
    CONSTRAINT FK_RefreshTokens_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId) ON DELETE CASCADE
);
CREATE INDEX IX_RefreshTokens_UserId ON dbo.RefreshTokens (UserId);
GO

CREATE TABLE dbo.AuditLogs
(
    AuditLogId    BIGINT        IDENTITY(1,1) NOT NULL,
    UserId        INT           NULL,
    Action        NVARCHAR(100) NOT NULL,
    EntityName    NVARCHAR(100) NOT NULL,
    EntityId      NVARCHAR(50)  NULL,
    Outcome       NVARCHAR(30)  NOT NULL,
    Details       NVARCHAR(MAX) NULL,
    OldValues     NVARCHAR(MAX) NULL,
    NewValues     NVARCHAR(MAX) NULL,
    IpAddress     NVARCHAR(45)  NULL,
    CorrelationId NVARCHAR(50)  NULL,
    CreatedAtUtc  DATETIME2(3)  NOT NULL CONSTRAINT DF_AuditLogs_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_AuditLogs PRIMARY KEY CLUSTERED (AuditLogId),
    CONSTRAINT FK_AuditLogs_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
CREATE INDEX IX_AuditLogs_UserId    ON dbo.AuditLogs (UserId);
CREATE INDEX IX_AuditLogs_Entity    ON dbo.AuditLogs (EntityName, EntityId);
CREATE INDEX IX_AuditLogs_CreatedAt ON dbo.AuditLogs (CreatedAtUtc);
GO

-- RBAC (the API currently uses Users.Role; these tables are ready for a permission-based model)
CREATE TABLE dbo.Roles
(
    RoleId INT           IDENTITY(1,1) NOT NULL,
    Code   NVARCHAR(50)  NOT NULL,
    NameAr NVARCHAR(100) NOT NULL,
    NameEn NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY CLUSTERED (RoleId),
    CONSTRAINT UQ_Roles_Code UNIQUE (Code)
);

CREATE TABLE dbo.Permissions
(
    PermissionId INT           IDENTITY(1,1) NOT NULL,
    Code         NVARCHAR(80)  NOT NULL,
    Description  NVARCHAR(250) NULL,
    CONSTRAINT PK_Permissions PRIMARY KEY CLUSTERED (PermissionId),
    CONSTRAINT UQ_Permissions_Code UNIQUE (Code)
);

CREATE TABLE dbo.RolePermissions
(
    RoleId       INT NOT NULL,
    PermissionId INT NOT NULL,
    CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),
    CONSTRAINT FK_RolePermissions_Roles       FOREIGN KEY (RoleId)       REFERENCES dbo.Roles (RoleId) ON DELETE CASCADE,
    CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions (PermissionId) ON DELETE CASCADE
);

CREATE TABLE dbo.UserRoles
(
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId) ON DELETE CASCADE,
    CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles (RoleId) ON DELETE CASCADE
);
GO

-- =====================================================================
-- 2. Core Licensing
-- =====================================================================
CREATE TABLE dbo.Institutes
(
    InstituteId       INT           IDENTITY(1,1) NOT NULL,
    LicenseNumber     NVARCHAR(50)  NOT NULL,
    Name              NVARCHAR(150) NOT NULL,
    NameEn            NVARCHAR(150) NULL,
    ManagerName       NVARCHAR(100) NOT NULL,
    Email             NVARCHAR(150) NULL,
    Address           NVARCHAR(250) NULL,
    City              NVARCHAR(100) NULL,
    Phone             NVARCHAR(30)  NULL,
    LicenseIssueDate  DATE          NOT NULL,
    LicenseExpiryDate DATE          NOT NULL,
    IsActive          BIT           NOT NULL CONSTRAINT DF_Institutes_IsActive DEFAULT 1,
    IsDeleted         BIT           NOT NULL CONSTRAINT DF_Institutes_IsDeleted DEFAULT 0,
    Notes             NVARCHAR(500) NULL,
    CreatedByUserId   INT           NULL,
    UpdatedByUserId   INT           NULL,
    CreatedAtUtc      DATETIME2(3)  NOT NULL CONSTRAINT DF_Institutes_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc      DATETIME2(3)  NULL,
    RowVersion        ROWVERSION,
    CONSTRAINT PK_Institutes PRIMARY KEY CLUSTERED (InstituteId),
    CONSTRAINT UQ_Institutes_LicenseNumber UNIQUE (LicenseNumber),
    CONSTRAINT CK_Institutes_LicenseDates CHECK (LicenseExpiryDate >= LicenseIssueDate),
    CONSTRAINT FK_Institutes_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL,
    CONSTRAINT FK_Institutes_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users (UserId) ON DELETE NO ACTION
);
GO

CREATE TABLE dbo.UserInstitutes
(
    UserId      INT NOT NULL,
    InstituteId INT NOT NULL,
    CONSTRAINT PK_UserInstitutes PRIMARY KEY (UserId, InstituteId),
    CONSTRAINT FK_UserInstitutes_Users      FOREIGN KEY (UserId)      REFERENCES dbo.Users (UserId) ON DELETE CASCADE,
    CONSTRAINT FK_UserInstitutes_Institutes FOREIGN KEY (InstituteId) REFERENCES dbo.Institutes (InstituteId)
);
GO

CREATE TABLE dbo.Trainers
(
    TrainerId      INT           IDENTITY(1,1) NOT NULL,
    InstituteId    INT           NOT NULL,
    FullName       NVARCHAR(150) NOT NULL,
    Qualification  NVARCHAR(150) NOT NULL,
    GraduationDate DATE          NULL,
    Phone          NVARCHAR(30)  NULL,
    Email          NVARCHAR(150) NULL,
    IsActive       BIT           NOT NULL CONSTRAINT DF_Trainers_IsActive DEFAULT 1,
    IsDeleted      BIT           NOT NULL CONSTRAINT DF_Trainers_IsDeleted DEFAULT 0,
    RowVersion     ROWVERSION,
    CONSTRAINT PK_Trainers PRIMARY KEY CLUSTERED (TrainerId),
    CONSTRAINT FK_Trainers_Institutes FOREIGN KEY (InstituteId) REFERENCES dbo.Institutes (InstituteId)
);
CREATE INDEX IX_Trainers_InstituteId ON dbo.Trainers (InstituteId);
GO

CREATE TABLE dbo.TrainingPrograms
(
    ProgramId     INT           IDENTITY(1,1) NOT NULL,
    Code          NVARCHAR(30)  NULL,
    Name          NVARCHAR(150) NOT NULL,
    NameEn        NVARCHAR(150) NULL,
    ProgramType   NVARCHAR(50)  NOT NULL,
    DurationHours DECIMAL(10, 2) NOT NULL,
    StartDate     DATE          NULL,
    EndDate       DATE          NULL,
    IsActive      BIT           NOT NULL CONSTRAINT DF_TrainingPrograms_IsActive DEFAULT 1,
    IsDeleted     BIT           NOT NULL CONSTRAINT DF_TrainingPrograms_IsDeleted DEFAULT 0,
    RowVersion    ROWVERSION,
    CONSTRAINT PK_TrainingPrograms PRIMARY KEY CLUSTERED (ProgramId),
    CONSTRAINT CK_TrainingPrograms_Duration CHECK (DurationHours > 0),
    CONSTRAINT CK_TrainingPrograms_Type CHECK (ProgramType IN (N'Diploma', N'Course', N'Workshop')),
    CONSTRAINT CK_TrainingPrograms_Dates CHECK (StartDate IS NULL OR EndDate IS NULL OR StartDate <= EndDate)
);
-- Filtered: a plain UNIQUE constraint would allow only ONE NULL code.
CREATE UNIQUE INDEX UX_TrainingPrograms_Code ON dbo.TrainingPrograms (Code) WHERE Code IS NOT NULL;
GO

CREATE TABLE dbo.InstitutePrograms
(
    InstituteProgramId INT  IDENTITY(1,1) NOT NULL,
    InstituteId        INT  NOT NULL,
    ProgramId          INT  NOT NULL,
    LicenseDate        DATE NOT NULL,
    ExpiryDate         DATE NULL,
    MaxCapacity        INT  NULL,
    IsActive           BIT  NOT NULL CONSTRAINT DF_InstitutePrograms_IsActive DEFAULT 1,
    RowVersion         ROWVERSION,
    CONSTRAINT PK_InstitutePrograms PRIMARY KEY CLUSTERED (InstituteProgramId),
    CONSTRAINT UQ_InstitutePrograms_Pair UNIQUE (InstituteId, ProgramId),
    CONSTRAINT CK_InstitutePrograms_Dates CHECK (ExpiryDate IS NULL OR ExpiryDate >= LicenseDate),
    CONSTRAINT CK_InstitutePrograms_Capacity CHECK (MaxCapacity IS NULL OR MaxCapacity > 0),
    CONSTRAINT FK_InstitutePrograms_Institutes FOREIGN KEY (InstituteId) REFERENCES dbo.Institutes (InstituteId),
    CONSTRAINT FK_InstitutePrograms_Programs   FOREIGN KEY (ProgramId)   REFERENCES dbo.TrainingPrograms (ProgramId)
);
CREATE INDEX IX_InstitutePrograms_ProgramId ON dbo.InstitutePrograms (ProgramId);
GO

CREATE TABLE dbo.TrainerPrograms
(
    TrainerId          INT NOT NULL,
    InstituteProgramId INT NOT NULL,
    CONSTRAINT PK_TrainerPrograms PRIMARY KEY (TrainerId, InstituteProgramId),
    CONSTRAINT FK_TrainerPrograms_Trainers          FOREIGN KEY (TrainerId)          REFERENCES dbo.Trainers (TrainerId) ON DELETE CASCADE,
    CONSTRAINT FK_TrainerPrograms_InstitutePrograms FOREIGN KEY (InstituteProgramId) REFERENCES dbo.InstitutePrograms (InstituteProgramId) ON DELETE CASCADE
);
GO

-- =====================================================================
-- 3. Trainees & Enrollments
-- =====================================================================
CREATE TABLE dbo.Trainees
(
    TraineeId    INT           IDENTITY(1,1) NOT NULL,
    NationalNo   NVARCHAR(50)  NULL,
    FullName     NVARCHAR(150) NOT NULL,
    DateOfBirth  DATE          NULL,
    Gender       NVARCHAR(10)  NULL,
    Address      NVARCHAR(250) NULL,
    Phone        NVARCHAR(30)  NULL,
    Email        NVARCHAR(150) NULL,
    IsDeleted    BIT           NOT NULL CONSTRAINT DF_Trainees_IsDeleted DEFAULT 0,
    CreatedAtUtc DATETIME2(3)  NOT NULL CONSTRAINT DF_Trainees_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc DATETIME2(3)  NULL,
    RowVersion   ROWVERSION,
    CONSTRAINT PK_Trainees PRIMARY KEY CLUSTERED (TraineeId),
    CONSTRAINT CK_Trainees_Gender CHECK (Gender IS NULL OR Gender IN (N'Male', N'Female'))
);
CREATE UNIQUE INDEX IX_Trainees_NationalNo ON dbo.Trainees (NationalNo) WHERE NationalNo IS NOT NULL;
GO

CREATE TABLE dbo.Enrollments
(
    EnrollmentId       INT           IDENTITY(1,1) NOT NULL,
    TraineeId          INT           NOT NULL,
    InstituteProgramId INT           NOT NULL,
    EnrollmentDate     DATE          NOT NULL,
    CompletionDate     DATE          NULL,
    AttendedHours      INT           NOT NULL CONSTRAINT DF_Enrollments_AttendedHours DEFAULT 0,
    Status             NVARCHAR(30)  NOT NULL CONSTRAINT DF_Enrollments_Status DEFAULT N'Active',
    WithdrawnDate      DATE          NULL,
    WithdrawalReason   NVARCHAR(250) NULL,
    RowVersion         ROWVERSION,
    CONSTRAINT PK_Enrollments PRIMARY KEY CLUSTERED (EnrollmentId),
    CONSTRAINT UQ_Enrollments_Pair UNIQUE (TraineeId, InstituteProgramId),
    CONSTRAINT CK_Enrollments_Status CHECK (Status IN (N'Active', N'Completed', N'Withdrawn')),
    CONSTRAINT CK_Enrollments_AttendedHours CHECK (AttendedHours >= 0),
    CONSTRAINT CK_Enrollments_CompletionRequired CHECK (Status <> N'Completed' OR CompletionDate IS NOT NULL),
    CONSTRAINT CK_Enrollments_Dates CHECK (CompletionDate IS NULL OR CompletionDate >= EnrollmentDate),
    CONSTRAINT CK_Enrollments_Withdrawal CHECK (Status <> N'Withdrawn' OR WithdrawnDate IS NOT NULL),
    CONSTRAINT CK_Enrollments_WithdrawnDates CHECK (WithdrawnDate IS NULL OR WithdrawnDate >= EnrollmentDate),
    CONSTRAINT FK_Enrollments_Trainees          FOREIGN KEY (TraineeId)          REFERENCES dbo.Trainees (TraineeId),
    CONSTRAINT FK_Enrollments_InstitutePrograms FOREIGN KEY (InstituteProgramId) REFERENCES dbo.InstitutePrograms (InstituteProgramId)
);
CREATE INDEX IX_Enrollments_InstituteProgramId ON dbo.Enrollments (InstituteProgramId);
GO

-- =====================================================================
-- 4. Certificates
-- =====================================================================
CREATE TABLE dbo.Certificates
(
    CertificateId      INT           IDENTITY(1,1) NOT NULL,
    CertificateNumber  NVARCHAR(50)  NOT NULL,
    VerificationCode   NVARCHAR(40)  NULL,
    EnrollmentId       INT           NOT NULL,
    Score              DECIMAL(5, 2) NULL,
    GradeValuation     NVARCHAR(50)  NOT NULL,
    ResultStatus       NVARCHAR(30)  NOT NULL,
    IssueDate          DATE          NOT NULL,
    AccreditationDate  DATE          NULL,
    IsAccredited       BIT           NOT NULL CONSTRAINT DF_Certificates_IsAccredited DEFAULT 0,
    AccreditedByUserId INT           NULL,
    PdfSha256          CHAR(64)      NULL,
    RevokedAtUtc       DATETIME2(3)  NULL,
    RevocationReason   NVARCHAR(250) NULL,
    RowVersion         ROWVERSION,
    CONSTRAINT PK_Certificates PRIMARY KEY CLUSTERED (CertificateId),
    CONSTRAINT UQ_Certificates_Number UNIQUE (CertificateNumber),
    CONSTRAINT UQ_Certificates_Enrollment UNIQUE (EnrollmentId),
    CONSTRAINT CK_Certificates_Result CHECK (ResultStatus IN (N'Passed', N'Failed')),
    CONSTRAINT CK_Certificates_Score CHECK (Score IS NULL OR Score BETWEEN 0 AND 100),
    CONSTRAINT CK_Certificates_Accreditation CHECK (IsAccredited = 0 OR AccreditationDate IS NOT NULL),
    CONSTRAINT CK_Certificates_Revocation CHECK (RevokedAtUtc IS NULL OR RevocationReason IS NOT NULL),
    CONSTRAINT FK_Certificates_Enrollments  FOREIGN KEY (EnrollmentId) REFERENCES dbo.Enrollments (EnrollmentId),
    CONSTRAINT FK_Certificates_AccreditedBy FOREIGN KEY (AccreditedByUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
CREATE UNIQUE INDEX UX_Certificates_VerificationCode ON dbo.Certificates (VerificationCode) WHERE VerificationCode IS NOT NULL;
GO

-- =====================================================================
-- 5. Fees & Payments
-- =====================================================================
CREATE TABLE dbo.FeeBonds
(
    FeeBondId          INT            IDENTITY(1,1) NOT NULL,
    BondNumber         NVARCHAR(50)   NOT NULL,
    InstituteProgramId INT            NOT NULL,
    BondDate           DATE           NOT NULL,
    Amount             DECIMAL(18, 2) NOT NULL,
    Currency           NVARCHAR(3)    NOT NULL CONSTRAINT DF_FeeBonds_Currency DEFAULT N'YER',
    Status             NVARCHAR(20)   NOT NULL CONSTRAINT DF_FeeBonds_Status DEFAULT N'Issued',
    Description        NVARCHAR(300)  NULL,
    CreatedByUserId    INT            NULL,
    IsDeleted          BIT            NOT NULL CONSTRAINT DF_FeeBonds_IsDeleted DEFAULT 0,
    CreatedAtUtc       DATETIME2(3)   NOT NULL CONSTRAINT DF_FeeBonds_CreatedAt DEFAULT SYSUTCDATETIME(),
    RowVersion         ROWVERSION,
    CONSTRAINT PK_FeeBonds PRIMARY KEY CLUSTERED (FeeBondId),
    CONSTRAINT UQ_FeeBonds_BondNumber UNIQUE (BondNumber),
    CONSTRAINT CK_FeeBonds_Amount CHECK (Amount > 0),
    CONSTRAINT CK_FeeBonds_Status CHECK (Status IN (N'Issued', N'PartiallyPaid', N'Paid', N'Cancelled')),
    CONSTRAINT FK_FeeBonds_InstitutePrograms FOREIGN KEY (InstituteProgramId) REFERENCES dbo.InstitutePrograms (InstituteProgramId),
    CONSTRAINT FK_FeeBonds_Users             FOREIGN KEY (CreatedByUserId)    REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
CREATE INDEX IX_FeeBonds_InstituteProgramId ON dbo.FeeBonds (InstituteProgramId);
CREATE INDEX IX_FeeBonds_CreatedByUserId    ON dbo.FeeBonds (CreatedByUserId);
GO

CREATE TABLE dbo.Payments
(
    PaymentId        INT            IDENTITY(1,1) NOT NULL,
    FeeBondId        INT            NOT NULL,
    ReceiptNumber    NVARCHAR(50)   NOT NULL,
    PaymentDate      DATE           NOT NULL,
    Amount           DECIMAL(18, 2) NOT NULL,
    PaymentMethod    NVARCHAR(30)   NOT NULL,
    ReferenceNo      NVARCHAR(60)   NULL,
    ReceivedByUserId INT            NULL,
    CreatedAtUtc     DATETIME2(3)   NOT NULL CONSTRAINT DF_Payments_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Payments PRIMARY KEY CLUSTERED (PaymentId),
    CONSTRAINT UQ_Payments_Receipt UNIQUE (ReceiptNumber),
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Method CHECK (PaymentMethod IN (N'Cash', N'BankTransfer', N'Check', N'Card')),
    CONSTRAINT FK_Payments_FeeBonds FOREIGN KEY (FeeBondId) REFERENCES dbo.FeeBonds (FeeBondId),
    CONSTRAINT FK_Payments_Users    FOREIGN KEY (ReceivedByUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
CREATE INDEX IX_Payments_FeeBondId ON dbo.Payments (FeeBondId);
GO

-- =====================================================================
-- 6. License Applications & Inspections
-- =====================================================================
CREATE TABLE dbo.LicenseApplications
(
    ApplicationId     INT           IDENTITY(1,1) NOT NULL,
    ApplicationNumber NVARCHAR(50)  NOT NULL,
    InstituteId       INT           NULL,
    ApplicantName     NVARCHAR(150) NOT NULL,
    RequestType       NVARCHAR(30)  NOT NULL,
    Status            NVARCHAR(30)  NOT NULL CONSTRAINT DF_LicenseApplications_Status DEFAULT N'Submitted',
    SubmittedAtUtc    DATETIME2(3)  NOT NULL CONSTRAINT DF_LicenseApplications_Submitted DEFAULT SYSUTCDATETIME(),
    ReviewedByUserId  INT           NULL,
    ReviewedAtUtc     DATETIME2(3)  NULL,
    RejectionReason   NVARCHAR(500) NULL,
    RowVersion        ROWVERSION,
    CONSTRAINT PK_LicenseApplications PRIMARY KEY CLUSTERED (ApplicationId),
    CONSTRAINT UQ_LicenseApplications_Number UNIQUE (ApplicationNumber),
    CONSTRAINT CK_LicenseApplications_Type      CHECK (RequestType IN (N'New', N'Renewal', N'ProgramAddition')),
    CONSTRAINT CK_LicenseApplications_Status    CHECK (Status IN (N'Submitted', N'UnderReview', N'Approved', N'Rejected')),
    CONSTRAINT CK_LicenseApplications_Rejection CHECK (Status <> N'Rejected' OR RejectionReason IS NOT NULL),
    CONSTRAINT FK_LicenseApplications_Institutes FOREIGN KEY (InstituteId)      REFERENCES dbo.Institutes (InstituteId),
    CONSTRAINT FK_LicenseApplications_Reviewer   FOREIGN KEY (ReviewedByUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
GO

-- NOTE: ActorUserId uses NO ACTION. Users -> LicenseApplications (SET NULL) -> ApplicationSteps (CASCADE)
-- already provides one cascade path; a second SET NULL path from Users would make SQL Server reject the table (error 1785).
CREATE TABLE dbo.ApplicationSteps
(
    ApplicationStepId INT           IDENTITY(1,1) NOT NULL,
    ApplicationId     INT           NOT NULL,
    StepName          NVARCHAR(100) NOT NULL,
    Decision          NVARCHAR(20)  NULL,
    Notes             NVARCHAR(500) NULL,
    ActorUserId       INT           NULL,
    ActionAtUtc       DATETIME2(3)  NOT NULL CONSTRAINT DF_ApplicationSteps_Action DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_ApplicationSteps PRIMARY KEY CLUSTERED (ApplicationStepId),
    CONSTRAINT CK_ApplicationSteps_Decision CHECK (Decision IS NULL OR Decision IN (N'Approved', N'Rejected', N'Returned')),
    CONSTRAINT FK_ApplicationSteps_Applications FOREIGN KEY (ApplicationId) REFERENCES dbo.LicenseApplications (ApplicationId) ON DELETE CASCADE,
    CONSTRAINT FK_ApplicationSteps_Actor        FOREIGN KEY (ActorUserId)   REFERENCES dbo.Users (UserId) ON DELETE NO ACTION
);
CREATE INDEX IX_ApplicationSteps_ApplicationId ON dbo.ApplicationSteps (ApplicationId);
GO

CREATE TABLE dbo.Inspections
(
    InspectionId    INT           IDENTITY(1,1) NOT NULL,
    InstituteId     INT           NOT NULL,
    InspectorUserId INT           NULL,
    InspectionDate  DATE          NOT NULL,
    Result          NVARCHAR(20)  NOT NULL,
    Findings        NVARCHAR(MAX) NULL,
    CONSTRAINT PK_Inspections PRIMARY KEY CLUSTERED (InspectionId),
    CONSTRAINT CK_Inspections_Result CHECK (Result IN (N'Passed', N'Failed', N'Conditional')),
    CONSTRAINT FK_Inspections_Institutes FOREIGN KEY (InstituteId)     REFERENCES dbo.Institutes (InstituteId),
    CONSTRAINT FK_Inspections_Users      FOREIGN KEY (InspectorUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
CREATE INDEX IX_Inspections_InstituteId ON dbo.Inspections (InstituteId);
GO

-- =====================================================================
-- 7. Documents & Notifications
-- =====================================================================
CREATE TABLE dbo.Documents
(
    DocumentId       INT           IDENTITY(1,1) NOT NULL,
    OwnerType        NVARCHAR(30)  NOT NULL,
    OwnerId          INT           NOT NULL,
    FileName         NVARCHAR(255) NOT NULL,
    ContentType      NVARCHAR(100) NOT NULL,
    StorageKey       NVARCHAR(500) NOT NULL,
    Sha256           CHAR(64)      NOT NULL,
    SizeBytes        BIGINT        NOT NULL,
    UploadedByUserId INT           NULL,
    UploadedAtUtc    DATETIME2(3)  NOT NULL CONSTRAINT DF_Documents_UploadedAt DEFAULT SYSUTCDATETIME(),
    IsDeleted        BIT           NOT NULL CONSTRAINT DF_Documents_IsDeleted DEFAULT 0,
    CONSTRAINT PK_Documents PRIMARY KEY CLUSTERED (DocumentId),
    CONSTRAINT CK_Documents_OwnerType CHECK (OwnerType IN (N'Institute', N'Trainee', N'Certificate', N'Application')),
    CONSTRAINT CK_Documents_Size CHECK (SizeBytes > 0),
    CONSTRAINT FK_Documents_Users FOREIGN KEY (UploadedByUserId) REFERENCES dbo.Users (UserId) ON DELETE SET NULL
);
CREATE INDEX IX_Documents_Owner ON dbo.Documents (OwnerType, OwnerId);
GO

CREATE TABLE dbo.Notifications
(
    NotificationId INT           IDENTITY(1,1) NOT NULL,
    UserId         INT           NULL,
    Title          NVARCHAR(150) NOT NULL,
    Message        NVARCHAR(500) NOT NULL,
    EntityName     NVARCHAR(100) NULL,
    EntityId       INT           NULL,
    IsRead         BIT           NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT 0,
    CreatedAtUtc   DATETIME2(3)  NOT NULL CONSTRAINT DF_Notifications_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Notifications PRIMARY KEY CLUSTERED (NotificationId),
    CONSTRAINT FK_Notifications_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId) ON DELETE CASCADE
);
CREATE INDEX IX_Notifications_User_Unread ON dbo.Notifications (UserId, IsRead);
GO

-- =====================================================================
-- 8. Views (reporting)
-- =====================================================================
CREATE OR ALTER VIEW dbo.vw_ExpiringLicenses AS
SELECT i.InstituteId, i.Name, i.LicenseNumber, i.LicenseExpiryDate,
       DATEDIFF(DAY, CAST(SYSUTCDATETIME() AS DATE), i.LicenseExpiryDate) AS DaysLeft
FROM dbo.Institutes i
WHERE i.IsDeleted = 0
  AND i.LicenseExpiryDate BETWEEN CAST(SYSUTCDATETIME() AS DATE) AND DATEADD(DAY, 90, CAST(SYSUTCDATETIME() AS DATE));
GO

CREATE OR ALTER VIEW dbo.vw_ProgramPassRates AS
SELECT tp.ProgramId, tp.Name AS ProgramName,
       COUNT(c.CertificateId) AS TotalCertificates,
       SUM(CASE WHEN c.ResultStatus = N'Passed' THEN 1 ELSE 0 END) AS PassedCount,
       CAST(100.0 * SUM(CASE WHEN c.ResultStatus = N'Passed' THEN 1 ELSE 0 END)
            / NULLIF(COUNT(c.CertificateId), 0) AS DECIMAL(5,2)) AS PassRatePercent
FROM dbo.TrainingPrograms tp
LEFT JOIN dbo.InstitutePrograms ip ON ip.ProgramId = tp.ProgramId
LEFT JOIN dbo.Enrollments e        ON e.InstituteProgramId = ip.InstituteProgramId
LEFT JOIN dbo.Certificates c       ON c.EnrollmentId = e.EnrollmentId
WHERE tp.IsDeleted = 0
GROUP BY tp.ProgramId, tp.Name;
GO

CREATE OR ALTER VIEW dbo.vw_InstituteRevenue AS
SELECT i.InstituteId, i.Name,
       ISNULL(b.TotalBonded, 0) AS TotalBonded,
       ISNULL(p.TotalPaid, 0)   AS TotalPaid
FROM dbo.Institutes i
LEFT JOIN (
    SELECT ip.InstituteId, SUM(fb.Amount) AS TotalBonded
    FROM dbo.FeeBonds fb
    JOIN dbo.InstitutePrograms ip ON ip.InstituteProgramId = fb.InstituteProgramId
    WHERE fb.IsDeleted = 0 AND fb.Status <> N'Cancelled'
    GROUP BY ip.InstituteId
) b ON b.InstituteId = i.InstituteId
LEFT JOIN (
    SELECT ip.InstituteId, SUM(pay.Amount) AS TotalPaid
    FROM dbo.Payments pay
    JOIN dbo.FeeBonds fb ON fb.FeeBondId = pay.FeeBondId
    JOIN dbo.InstitutePrograms ip ON ip.InstituteProgramId = fb.InstituteProgramId
    GROUP BY ip.InstituteId
) p ON p.InstituteId = i.InstituteId
WHERE i.IsDeleted = 0;
GO

PRINT N'TVETLicensingDB v2 schema created successfully (23 tables, 3 views).';
GO
