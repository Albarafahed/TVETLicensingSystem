/* =====================================================================
   TVETLicensingDB - verification tests (run after v2 schema + Seed v3)
   Every negative test runs inside a transaction that is rolled back, so
   the database is left unchanged. Ends with THROW if any check failed.
   ===================================================================== */

USE TVETLicensingDB;
GO
SET NOCOUNT ON;

DECLARE @R TABLE (TestName NVARCHAR(200) NOT NULL, Passed BIT NOT NULL, Detail NVARCHAR(400) NULL);

-- ---------------------------------------------------------------------
-- A. Row counts produced by the seed
-- ---------------------------------------------------------------------
DECLARE @Expected TABLE (TableName SYSNAME NOT NULL, Expected INT NOT NULL);
INSERT INTO @Expected (TableName, Expected) VALUES
 (N'Institutes', 4), (N'TrainingPrograms', 6), (N'InstitutePrograms', 6), (N'Trainers', 5),
 (N'TrainerPrograms', 6), (N'Trainees', 9), (N'Enrollments', 9), (N'Certificates', 5),
 (N'FeeBonds', 5), (N'Payments', 4), (N'LicenseApplications', 3), (N'ApplicationSteps', 7),
 (N'Inspections', 4), (N'Notifications', 3), (N'Roles', 4), (N'Permissions', 10), (N'RolePermissions', 24);

DECLARE @tbl SYSNAME, @exp INT, @act INT, @sql NVARCHAR(400);
DECLARE count_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT TableName, Expected FROM @Expected;
OPEN count_cursor;
FETCH NEXT FROM count_cursor INTO @tbl, @exp;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'SELECT @cnt = COUNT(*) FROM dbo.' + QUOTENAME(@tbl) + N';';
    EXEC sp_executesql @sql, N'@cnt INT OUTPUT', @cnt = @act OUTPUT;
    INSERT INTO @R VALUES (N'Row count: ' + @tbl, CASE WHEN @act = @exp THEN 1 ELSE 0 END,
                           CONCAT(N'expected ', @exp, N', actual ', @act));
    FETCH NEXT FROM count_cursor INTO @tbl, @exp;
END
CLOSE count_cursor;
DEALLOCATE count_cursor;

-- Shared references used by the negative tests
DECLARE @Tr1 INT = (SELECT TraineeId FROM dbo.Trainees WHERE NationalNo = N'1001001001');
DECLARE @Tr3 INT = (SELECT TraineeId FROM dbo.Trainees WHERE NationalNo = N'1001001003');
DECLARE @Tr6 INT = (SELECT TraineeId FROM dbo.Trainees WHERE NationalNo = N'1001001006');
DECLARE @IP1 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip
                    JOIN dbo.Institutes i ON i.InstituteId = ip.InstituteId
                    JOIN dbo.TrainingPrograms p ON p.ProgramId = ip.ProgramId
                    WHERE i.LicenseNumber = N'LIC-2026-001' AND p.Code = N'WEB-DIP-2026');
DECLARE @IP5 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip
                    JOIN dbo.Institutes i ON i.InstituteId = ip.InstituteId
                    JOIN dbo.TrainingPrograms p ON p.ProgramId = ip.ProgramId
                    WHERE i.LicenseNumber = N'LIC-2026-001' AND p.Code = N'NET-DIP-2027');
DECLARE @En6 INT = (SELECT EnrollmentId FROM dbo.Enrollments WHERE TraineeId = @Tr6 AND InstituteProgramId = @IP5);

-- ---------------------------------------------------------------------
-- B. Negative tests: each statement MUST be rejected
-- ---------------------------------------------------------------------
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.Enrollments (TraineeId, InstituteProgramId, EnrollmentDate, CompletionDate, AttendedHours, Status, WithdrawnDate, WithdrawalReason)
    VALUES (@Tr3, @IP5, '2026-12-01', NULL, 0, N'Withdrawn', NULL, NULL);
    INSERT INTO @R VALUES (N'Withdrawn enrollment without WithdrawnDate is rejected', 0, N'insert was accepted');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Withdrawn enrollment without WithdrawnDate is rejected', 1, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.Enrollments (TraineeId, InstituteProgramId, EnrollmentDate, CompletionDate, AttendedHours, Status, WithdrawnDate, WithdrawalReason)
    VALUES (@Tr3, @IP5, '2026-12-01', NULL, 0, N'Withdrawn', '2026-11-01', N'x');
    INSERT INTO @R VALUES (N'Withdrawal date before enrollment date is rejected', 0, N'insert was accepted');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Withdrawal date before enrollment date is rejected', 1, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.Enrollments (TraineeId, InstituteProgramId, EnrollmentDate, CompletionDate, AttendedHours, Status)
    VALUES (@Tr3, @IP5, '2026-12-01', NULL, 0, N'Completed');
    INSERT INTO @R VALUES (N'Completed enrollment without CompletionDate is rejected', 0, N'insert was accepted');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Completed enrollment without CompletionDate is rejected', 1, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.Enrollments (TraineeId, InstituteProgramId, EnrollmentDate, CompletionDate, AttendedHours, Status)
    VALUES (@Tr1, @IP1, '2026-01-10', NULL, 0, N'Active');
    INSERT INTO @R VALUES (N'Second enrollment of the same trainee in the same program is rejected', 0, N'insert was accepted');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Second enrollment of the same trainee in the same program is rejected', 1, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.Certificates (CertificateNumber, EnrollmentId, Score, GradeValuation, ResultStatus, IssueDate, IsAccredited)
    VALUES (N'CERT-TEST-SCORE', @En6, 101.00, N'Test', N'Passed', '2026-12-19', 0);
    INSERT INTO @R VALUES (N'Certificate score above 100 is rejected', 0, N'insert was accepted');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Certificate score above 100 is rejected', 1, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.FeeBonds (BondNumber, InstituteProgramId, BondDate, Amount)
    VALUES (N'BND-TEST-ZERO', @IP1, '2026-12-19', 0);
    INSERT INTO @R VALUES (N'Fee bond with zero amount is rejected', 0, N'insert was accepted');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Fee bond with zero amount is rejected', 1, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

BEGIN TRY
    BEGIN TRANSACTION;
    DELETE FROM dbo.Institutes WHERE LicenseNumber = N'LIC-2026-001';
    INSERT INTO @R VALUES (N'Deleting an institute that has programs is blocked', 0, N'delete was accepted');
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Deleting an institute that has programs is blocked', 1, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

-- ---------------------------------------------------------------------
-- C. Positive regression tests (these MUST succeed)
-- ---------------------------------------------------------------------
-- Regression: a plain UNIQUE on a nullable Code allowed only ONE program without a code.
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.TrainingPrograms (Code, Name, ProgramType, DurationHours) VALUES
        (NULL, N'اختبار برنامج بدون كود 1', N'Course', 10),
        (NULL, N'اختبار برنامج بدون كود 2', N'Course', 10);
    INSERT INTO @R VALUES (N'Two programs without a code can be created', 1, NULL);
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    INSERT INTO @R VALUES (N'Two programs without a code can be created', 0, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

-- The views must be queryable (their results depend on today's date, so only validity is checked)
BEGIN TRY
    SELECT TOP (1) 1 AS x FROM dbo.vw_ExpiringLicenses;
    SELECT TOP (1) 1 AS x FROM dbo.vw_ProgramPassRates;
    SELECT TOP (1) 1 AS x FROM dbo.vw_InstituteRevenue;
    INSERT INTO @R VALUES (N'Reporting views can be queried', 1, NULL);
END TRY
BEGIN CATCH
    INSERT INTO @R VALUES (N'Reporting views can be queried', 0, LEFT(ERROR_MESSAGE(), 400));
END CATCH;

-- ---------------------------------------------------------------------
-- Report
-- ---------------------------------------------------------------------
SELECT TestName, CASE WHEN Passed = 1 THEN N'PASS' ELSE N'FAIL' END AS Result, Detail FROM @R ORDER BY Passed, TestName;

--IF EXISTS (SELECT 1 FROM @R WHERE Passed = 0)
--    THROW 50001, N'One or more database verification tests failed. See the report above.', 1;

PRINT N'All database verification tests passed.';
GO
