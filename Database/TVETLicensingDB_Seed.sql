/* =====================================================================
   TVETLicensingDB - Seed v3 (realistic Arabic/English test data)
   Run AFTER the v2 create script on an EMPTY database.
   No users are seeded: create the first admin via POST /api/Auth/Register.
   ===================================================================== */

USE TVETLicensingDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- ---------------------------------------------------------------------
-- 1. Roles & Permissions
-- ---------------------------------------------------------------------
INSERT INTO dbo.Roles (Code, NameAr, NameEn) VALUES
(N'Admin',   N'مدير النظام',   N'System Administrator'),
(N'Manager', N'مدير ترخيص',    N'Licensing Manager'),
(N'Staff',   N'موظف',          N'Staff'),
(N'Viewer',  N'مشاهد',         N'Viewer');

INSERT INTO dbo.Permissions (Code, Description) VALUES
(N'Institute.View',       N'عرض المعاهد'),
(N'Institute.Manage',     N'إضافة وتعديل المعاهد'),
(N'Program.Manage',       N'إدارة البرامج والترخيص'),
(N'Trainee.Manage',       N'إدارة المتدربين والتسجيل'),
(N'Certificate.Issue',    N'إصدار الشهادات'),
(N'Certificate.Accredit', N'اعتماد الشهادات'),
(N'Fee.Manage',           N'إدارة السندات والرسوم'),
(N'Report.View',          N'عرض التقارير'),
(N'User.Manage',          N'إدارة المستخدمين والصلاحيات'),
(N'Audit.View',           N'عرض سجل التدقيق');

-- Admin: كل الصلاحيات
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.RoleId, p.PermissionId FROM dbo.Roles r CROSS JOIN dbo.Permissions p WHERE r.Code = N'Admin';

-- Manager
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.RoleId, p.PermissionId FROM dbo.Roles r JOIN dbo.Permissions p ON 1 = 1
WHERE r.Code = N'Manager'
  AND p.Code IN (N'Institute.View', N'Institute.Manage', N'Program.Manage', N'Trainee.Manage',
                 N'Certificate.Issue', N'Certificate.Accredit', N'Fee.Manage', N'Report.View');

-- Staff
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.RoleId, p.PermissionId FROM dbo.Roles r JOIN dbo.Permissions p ON 1 = 1
WHERE r.Code = N'Staff'
  AND p.Code IN (N'Institute.View', N'Trainee.Manage', N'Certificate.Issue', N'Report.View');

-- Viewer
INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
SELECT r.RoleId, p.PermissionId FROM dbo.Roles r JOIN dbo.Permissions p ON 1 = 1
WHERE r.Code = N'Viewer'
  AND p.Code IN (N'Institute.View', N'Report.View');

-- ---------------------------------------------------------------------
-- 2. Institutes
-- ---------------------------------------------------------------------
INSERT INTO dbo.Institutes (LicenseNumber, Name, NameEn, ManagerName, Email, Address, Phone, LicenseIssueDate, LicenseExpiryDate, IsActive, Notes) VALUES
(N'LIC-2026-001', N'معهد المستقبل للتدريب التقني', N'Future Institute for Technical Training',
 N'أ. خالد عبدالله السالم', N'info@future-institute.example', N'شارع الستين - مبنى 14', N'771100200',
 '2025-01-15', '2027-01-15', 1, N'مرخص لبرامج الحاسوب والبرمجة'),
(N'LIC-2026-002', N'معهد الرواد المهني العالي', N'Al-Rowad Higher Vocational Institute',
 N'م. سارة محمد الحداد', N'contact@alrowad.example', N'حي الجامعة - شارع 22', N'772200300',
 '2025-06-01', '2027-06-01', 1, N'مرخص للبرامج الهندسية والإدارية'),
(N'LIC-2026-003', N'مركز الإبداع للغات والتأهيل', N'Ibdaa Languages & Training Center',
 N'د. طارق علي المنصور', N'ibdaa@example.com', N'المركز التجاري - الدور الثالث', N'773300400',
 '2024-03-10', '2026-03-10', 0, N'منتهي الصلاحية - تجديد الترخيص قيد المتابعة'),
(N'LIC-2026-004', N'معهد النجاح للحاسوب والتقنية', N'Al-Najah Institute for Computing & Technology',
 N'أ. محمد يوسف الأهدل', N'info@najah-institute.example', N'شارع الزبيري - مبنى 5', N'774400500',
 '2025-02-15', '2027-02-15', 1, N'مرخص لدورات الحاسوب الأساسية');

-- ---------------------------------------------------------------------
-- 3. Training Programs
-- ---------------------------------------------------------------------
INSERT INTO dbo.TrainingPrograms (Code, Name, NameEn, ProgramType, DurationHours, StartDate, EndDate, IsActive) VALUES
(N'WEB-DIP-2026', N'دبلوم تطوير تطبيقات الويب وسطح المكتب', N'Web & Desktop Application Development Diploma', N'Diploma', 360, '2026-01-10', '2026-09-10', 1),
(N'ACC-DIP-2026', N'دبلوم المحاسبة الإلكترونية والإدارة',    N'E-Accounting & Management Diploma',           N'Diploma', 300, '2026-02-01', '2026-08-30', 1),
(N'ELE-CRS-2026', N'دورة الصيانة الكهربائية والتحكم الصناعي', N'Electrical Maintenance & Industrial Control',  N'Course',  120, '2026-03-01', '2026-05-15', 1),
(N'ENG-CRS-2026', N'دورة اللغة الإنجليزية للأعمال',           N'Business English Course',                     N'Course',   90, '2026-04-01', '2026-06-01', 1),
(N'NET-DIP-2027', N'دبلوم الشبكات وأمن المعلومات',           N'Networking & Information Security Diploma',   N'Diploma', 300, '2027-01-05', '2027-07-30', 1),
(N'PC-CRS-2026',  N'دورة الحاسوب الأساسي',                    N'Basic Computer Skills Course',                N'Course',   60, '2026-10-01', '2026-12-15', 1);

-- ---------------------------------------------------------------------
-- 4. Institute ↔ Program licenses
-- ---------------------------------------------------------------------
INSERT INTO dbo.InstitutePrograms (InstituteId, ProgramId, LicenseDate, ExpiryDate, MaxCapacity, IsActive) VALUES
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'),
 (SELECT ProgramId FROM dbo.TrainingPrograms WHERE Code=N'WEB-DIP-2026'), '2025-01-20', '2027-01-15', 30, 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'),
 (SELECT ProgramId FROM dbo.TrainingPrograms WHERE Code=N'ACC-DIP-2026'), '2025-02-01', '2027-01-15', 30, 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-002'),
 (SELECT ProgramId FROM dbo.TrainingPrograms WHERE Code=N'ELE-CRS-2026'), '2025-06-10', '2027-06-01', 20, 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-003'),
 (SELECT ProgramId FROM dbo.TrainingPrograms WHERE Code=N'ENG-CRS-2026'), '2024-03-15', '2026-03-10', 25, 0),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'),
 (SELECT ProgramId FROM dbo.TrainingPrograms WHERE Code=N'NET-DIP-2027'), '2026-11-01', '2027-01-15', 25, 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-004'),
 (SELECT ProgramId FROM dbo.TrainingPrograms WHERE Code=N'PC-CRS-2026'), '2025-09-01', '2027-02-15', 20, 1);

DECLARE @IP1 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip JOIN dbo.Institutes i ON i.InstituteId=ip.InstituteId JOIN dbo.TrainingPrograms p ON p.ProgramId=ip.ProgramId WHERE i.LicenseNumber=N'LIC-2026-001' AND p.Code=N'WEB-DIP-2026');
DECLARE @IP2 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip JOIN dbo.Institutes i ON i.InstituteId=ip.InstituteId JOIN dbo.TrainingPrograms p ON p.ProgramId=ip.ProgramId WHERE i.LicenseNumber=N'LIC-2026-001' AND p.Code=N'ACC-DIP-2026');
DECLARE @IP3 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip JOIN dbo.Institutes i ON i.InstituteId=ip.InstituteId JOIN dbo.TrainingPrograms p ON p.ProgramId=ip.ProgramId WHERE i.LicenseNumber=N'LIC-2026-002' AND p.Code=N'ELE-CRS-2026');
DECLARE @IP4 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip JOIN dbo.Institutes i ON i.InstituteId=ip.InstituteId JOIN dbo.TrainingPrograms p ON p.ProgramId=ip.ProgramId WHERE i.LicenseNumber=N'LIC-2026-003' AND p.Code=N'ENG-CRS-2026');
DECLARE @IP5 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip JOIN dbo.Institutes i ON i.InstituteId=ip.InstituteId JOIN dbo.TrainingPrograms p ON p.ProgramId=ip.ProgramId WHERE i.LicenseNumber=N'LIC-2026-001' AND p.Code=N'NET-DIP-2027');
DECLARE @IP6 INT = (SELECT ip.InstituteProgramId FROM dbo.InstitutePrograms ip JOIN dbo.Institutes i ON i.InstituteId=ip.InstituteId JOIN dbo.TrainingPrograms p ON p.ProgramId=ip.ProgramId WHERE i.LicenseNumber=N'LIC-2026-004' AND p.Code=N'PC-CRS-2026');

-- ---------------------------------------------------------------------
-- 5. Trainers & their programs
-- ---------------------------------------------------------------------
INSERT INTO dbo.Trainers (InstituteId, FullName, Qualification, GraduationDate, Phone, Email, IsActive) VALUES
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'), N'م. عمر حسن القحطاني',  N'بكالوريوس هندسة برمجيات',    '2018-07-15', N'770112233', N'omar.q@example.com', 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'), N'أ. ريم سالم العامري',   N'ماجستير إدارة أعمال',         '2020-06-20', N'770223344', N'reem.a@example.com', 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-002'), N'م. ياسر ناصر البكري',   N'بكالوريوس هندسة كهربائية',    '2017-08-01', N'770334455', N'yasser.b@example.com', 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-003'), N'أ. نورة فهد الشرعبي',   N'بكالوريوس لغة إنجليزية',      '2019-06-10', N'770445566', N'noura.s@example.com', 1),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-004'), N'أ. هدى ماجد الوصابي',    N'بكالوريوس تقنية المعلومات',   '2021-09-05', N'774500600', N'huda.w@example.com', 1);

INSERT INTO dbo.TrainerPrograms (TrainerId, InstituteProgramId) VALUES
((SELECT TrainerId FROM dbo.Trainers WHERE FullName=N'م. عمر حسن القحطاني'), @IP1),
((SELECT TrainerId FROM dbo.Trainers WHERE FullName=N'م. عمر حسن القحطاني'), @IP5),
((SELECT TrainerId FROM dbo.Trainers WHERE FullName=N'أ. ريم سالم العامري'),  @IP2),
((SELECT TrainerId FROM dbo.Trainers WHERE FullName=N'م. ياسر ناصر البكري'),  @IP3),
((SELECT TrainerId FROM dbo.Trainers WHERE FullName=N'أ. نورة فهد الشرعبي'),  @IP4),
((SELECT TrainerId FROM dbo.Trainers WHERE FullName=N'أ. هدى ماجد الوصابي'),   @IP6);

-- ---------------------------------------------------------------------
-- 6. Trainees
-- ---------------------------------------------------------------------
INSERT INTO dbo.Trainees (NationalNo, FullName, DateOfBirth, Gender, Address, Phone, Email) VALUES
(N'1001001001', N'أحمد محمد علي المقطري',        '2001-04-12', N'Male',   N'الحي الغربي - شارع النصر',   N'777111222', N'ahmed.m@example.com'),
(N'1001001002', N'فاطمة سعيد أحمد الزبيري',      '2000-11-03', N'Female', N'شارع تعز - جوار المسجد',     N'777222333', N'fatima.z@example.com'),
(N'1001001003', N'عبدالرحمن خالد صالح الحميري',  '1999-07-25', N'Male',   N'حي السلام - مبنى 8',         N'777333444', NULL),
(N'1001001004', N'مريم عبدالله يحيى الصلاحي',    '2003-01-18', N'Female', N'شارع العدين - الدور الثاني', N'777444555', N'maryam.s@example.com'),
(N'1001001005', N'يوسف عادل قاسم الأغبري',       '2002-05-09', N'Male',   N'حي الثورة - شارع 14',        N'777555666', NULL),
(N'1001001006', N'نجلاء أحمد الشامي',            '2002-09-30', N'Female', N'حي الجامعة - شارع 22',      N'777666777', N'najla.sh@example.com'),
(N'1001001007', N'محمد صادق الروداني',           '1998-02-14', N'Male',   N'شارع الستين - مبنى 3',      N'777777888', NULL),
(N'1001001008', N'لبنى حسين المقرمي',            '2004-06-01', N'Female', N'حي السبعين - شارع 9',       N'777888999', N'lubna.m@example.com'),
(N'1001001009', N'سامي ناجي الأهدل',             '1999-11-20', N'Male',   N'شارع الزبيري - الدور الأول', N'777999000', NULL);

-- ---------------------------------------------------------------------
-- 7. Enrollments
-- ---------------------------------------------------------------------
INSERT INTO dbo.Enrollments (TraineeId, InstituteProgramId, EnrollmentDate, CompletionDate, AttendedHours, Status, WithdrawnDate, WithdrawalReason) VALUES
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001001'), @IP1, '2026-01-10', '2026-09-10', 355, N'Completed', NULL, NULL),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001002'), @IP1, '2026-01-10', '2026-09-10', 360, N'Completed', NULL, NULL),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001003'), @IP2, '2026-02-01', '2026-08-30', 290, N'Completed', NULL, NULL),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001004'), @IP3, '2026-03-01', '2026-05-15', 118, N'Completed', NULL, NULL),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001005'), @IP4, '2026-04-01', NULL,         60, N'Withdrawn', '2026-06-01', N'انتهت صلاحية ترخيص البرنامج'),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001006'), @IP5, '2026-11-10', NULL,         40, N'Active', NULL, NULL),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001007'), @IP6, '2026-10-01', '2026-12-15', 60, N'Completed', NULL, NULL),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001008'), @IP6, '2026-10-01', NULL,         45, N'Active', NULL, NULL),
((SELECT TraineeId FROM dbo.Trainees WHERE NationalNo=N'1001001009'), @IP1, '2026-01-10', '2026-09-10', 340, N'Completed', NULL, NULL);

-- ---------------------------------------------------------------------
-- 8. Certificates
-- ---------------------------------------------------------------------
INSERT INTO dbo.Certificates (CertificateNumber, VerificationCode, EnrollmentId, Score, GradeValuation, ResultStatus, IssueDate, AccreditationDate, IsAccredited, RevokedAtUtc, RevocationReason) VALUES
(N'CERT-2026-0001', N'VRF-7KQ2-A1B9',
 (SELECT e.EnrollmentId FROM dbo.Enrollments e JOIN dbo.Trainees t ON t.TraineeId=e.TraineeId WHERE t.NationalNo=N'1001001001' AND e.InstituteProgramId=@IP1),
 92.50, N'ممتاز', N'Passed', '2026-09-20', '2026-09-25', 1, NULL, NULL),
(N'CERT-2026-0002', N'VRF-3MZ8-C4D2',
 (SELECT e.EnrollmentId FROM dbo.Enrollments e JOIN dbo.Trainees t ON t.TraineeId=e.TraineeId WHERE t.NationalNo=N'1001001002' AND e.InstituteProgramId=@IP1),
 86.00, N'جيد جداً', N'Passed', '2026-09-20', NULL, 0, NULL, NULL),
(N'CERT-2026-0003', N'VRF-9PX5-E7F3',
 (SELECT e.EnrollmentId FROM dbo.Enrollments e JOIN dbo.Trainees t ON t.TraineeId=e.TraineeId WHERE t.NationalNo=N'1001001004' AND e.InstituteProgramId=@IP3),
 89.00, N'جيد جداً', N'Passed', '2026-05-25', '2026-06-01', 1, NULL, NULL),
(N'CERT-2026-0004', N'VRF-2RT6-G8H1',
 (SELECT e.EnrollmentId FROM dbo.Enrollments e JOIN dbo.Trainees t ON t.TraineeId=e.TraineeId WHERE t.NationalNo=N'1001001007' AND e.InstituteProgramId=@IP6),
 91.00, N'ممتاز', N'Passed', '2026-12-18', NULL, 0, NULL, NULL),
(N'CERT-2026-0005', N'VRF-5LW4-J2K7',
 (SELECT e.EnrollmentId FROM dbo.Enrollments e JOIN dbo.Trainees t ON t.TraineeId=e.TraineeId WHERE t.NationalNo=N'1001001009' AND e.InstituteProgramId=@IP1),
 48.00, N'راسب', N'Failed', '2026-09-20', NULL, 0, NULL, NULL);

-- ---------------------------------------------------------------------
-- 9. Fee bonds & payments
-- ---------------------------------------------------------------------
INSERT INTO dbo.FeeBonds (BondNumber, InstituteProgramId, BondDate, Amount, Currency, Status, Description, CreatedByUserId) VALUES
(N'BND-2026-1001', @IP1, '2026-01-15', 50000, N'YER', N'Paid',          N'رسوم ترخيص واعتماد دبلوم البرمجة - الدفعة الأولى', NULL),
(N'BND-2026-1002', @IP2, '2026-02-05', 35000, N'YER', N'PartiallyPaid', N'رسوم ترخيص دبلوم المحاسبة الإلكترونية',          NULL),
(N'BND-2026-1003', @IP3, '2026-03-05', 25000, N'YER', N'Issued',        N'رسوم تصديق دورة الصيانة الكهربائية',               NULL),
(N'BND-2026-1004', @IP5, '2026-11-02', 45000, N'YER', N'Issued',        N'رسوم ترخيص دبلوم الشبكات وأمن المعلومات',         NULL),
(N'BND-2026-1005', @IP6, '2026-09-05', 20000, N'YER', N'PartiallyPaid', N'رسوم اعتماد دورة الحاسوب الأساسي',               NULL);

INSERT INTO dbo.Payments (FeeBondId, ReceiptNumber, PaymentDate, Amount, PaymentMethod, ReferenceNo, ReceivedByUserId) VALUES
((SELECT FeeBondId FROM dbo.FeeBonds WHERE BondNumber=N'BND-2026-1001'), N'RCP-2026-0001', '2026-01-20', 30000, N'Cash',         NULL,        NULL),
((SELECT FeeBondId FROM dbo.FeeBonds WHERE BondNumber=N'BND-2026-1001'), N'RCP-2026-0002', '2026-02-10', 20000, N'BankTransfer',  N'TRX-88121', NULL),
((SELECT FeeBondId FROM dbo.FeeBonds WHERE BondNumber=N'BND-2026-1002'), N'RCP-2026-0003', '2026-02-20', 15000, N'BankTransfer',  N'TRX-88407', NULL),
((SELECT FeeBondId FROM dbo.FeeBonds WHERE BondNumber=N'BND-2026-1005'), N'RCP-2026-0004', '2026-09-15', 5000,  N'Card',          N'CRD-30192', NULL);

-- ---------------------------------------------------------------------
-- 10. License applications & steps
-- ---------------------------------------------------------------------
INSERT INTO dbo.LicenseApplications (ApplicationNumber, InstituteId, ApplicantName, RequestType, Status, SubmittedAtUtc, ReviewedAtUtc, RejectionReason) VALUES
(N'APP-2026-001', (SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-004'),
 N'معهد النجاح للحاسوب والتقنية', N'ProgramAddition', N'Approved',    '2026-08-01', '2026-08-20', NULL),
(N'APP-2026-002', (SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-003'),
 N'مركز الإبداع للغات والتأهيل', N'Renewal', N'Rejected', '2026-03-01', '2026-03-25', N'لم تُستكمل المستندات المطلوبة للتجديد'),
(N'APP-2026-003', (SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'),
 N'معهد المستقبل للتدريب التقني', N'ProgramAddition', N'UnderReview', '2026-12-01', NULL, NULL);

INSERT INTO dbo.ApplicationSteps (ApplicationId, StepName, Decision, Notes, ActorUserId, ActionAtUtc) VALUES
((SELECT ApplicationId FROM dbo.LicenseApplications WHERE ApplicationNumber=N'APP-2026-001'), N'استلام الطلب',       NULL,        N'اكتملت المستندات',              NULL, '2026-08-01'),
((SELECT ApplicationId FROM dbo.LicenseApplications WHERE ApplicationNumber=N'APP-2026-001'), N'مراجعة المستندات',   N'Approved', N'مطابقة للاشتراطات',              NULL, '2026-08-10'),
((SELECT ApplicationId FROM dbo.LicenseApplications WHERE ApplicationNumber=N'APP-2026-001'), N'التفتيش الميداني',   N'Approved', N'المعمل مجهز بالكامل',            NULL, '2026-08-18'),
((SELECT ApplicationId FROM dbo.LicenseApplications WHERE ApplicationNumber=N'APP-2026-002'), N'استلام الطلب',       NULL,        NULL,                              NULL, '2026-03-01'),
((SELECT ApplicationId FROM dbo.LicenseApplications WHERE ApplicationNumber=N'APP-2026-002'), N'مراجعة المستندات',   N'Returned', N'ينقص شهادة السلامة المهنية',     NULL, '2026-03-10'),
((SELECT ApplicationId FROM dbo.LicenseApplications WHERE ApplicationNumber=N'APP-2026-002'), N'قرار نهائي',           N'Rejected', N'لم يُستكمل النقص خلال المدة',    NULL, '2026-03-25'),
((SELECT ApplicationId FROM dbo.LicenseApplications WHERE ApplicationNumber=N'APP-2026-003'), N'استلام الطلب',       NULL,        N'طلب إضافة دبلوم الشبكات',        NULL, '2026-12-01');

-- ---------------------------------------------------------------------
-- 11. Inspections
-- ---------------------------------------------------------------------
INSERT INTO dbo.Inspections (InstituteId, InspectorUserId, InspectionDate, Result, Findings) VALUES
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'), NULL, '2026-06-15', N'Passed',
 N'المعامل مطابقة للاشتراطات، وسجلات المتدربين منظمة'),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-002'), NULL, '2026-07-10', N'Conditional',
 N'يلزم توفير طفايات حريق في ورشة الكهرباء خلال 60 يوماً'),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-003'), NULL, '2026-02-20', N'Failed',
 N'غياب المعامل ووسائل التدريب المعتمدة'),
((SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-004'), NULL, '2026-08-25', N'Passed',
 N'أجهزة الحاسوب كافية، والبيئة التدريبية مناسبة');

-- ---------------------------------------------------------------------
-- 12. Notifications (UserId NULL = موجه لكل المديرين)
-- ---------------------------------------------------------------------
INSERT INTO dbo.Notifications (UserId, Title, Message, EntityName, EntityId, IsRead) VALUES
(NULL, N'ترخيص يقترب من الانتهاء', N'ترخيص معهد المستقبل ينتهي في 2027-01-15، يلزم بدء إجراءات التجديد',
 N'Institutes', (SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-001'), 0),
(NULL, N'ترخيص يقترب من الانتهاء', N'ترخيص معهد النجاح ينتهي في 2027-02-15',
 N'Institutes', (SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-004'), 0),
(NULL, N'ترخيص منتهٍ', N'ترخيص مركز الإبداع انتهى في 2026-03-10 ولم يُجدَّد',
 N'Institutes', (SELECT InstituteId FROM dbo.Institutes WHERE LicenseNumber=N'LIC-2026-003'), 0);

COMMIT TRANSACTION;
PRINT N'TVETLicensingDB Seed v3 inserted successfully!';
GO

-- ---------------------------------------------------------------------
-- Quick verification
-- ---------------------------------------------------------------------
SELECT N'Institutes' AS TableName, COUNT(*) AS Rows FROM dbo.Institutes
UNION ALL SELECT N'TrainingPrograms', COUNT(*) FROM dbo.TrainingPrograms
UNION ALL SELECT N'Trainers', COUNT(*) FROM dbo.Trainers
UNION ALL SELECT N'Trainees', COUNT(*) FROM dbo.Trainees
UNION ALL SELECT N'Enrollments', COUNT(*) FROM dbo.Enrollments
UNION ALL SELECT N'Certificates', COUNT(*) FROM dbo.Certificates
UNION ALL SELECT N'FeeBonds', COUNT(*) FROM dbo.FeeBonds
UNION ALL SELECT N'Payments', COUNT(*) FROM dbo.Payments
UNION ALL SELECT N'LicenseApplications', COUNT(*) FROM dbo.LicenseApplications
UNION ALL SELECT N'Inspections', COUNT(*) FROM dbo.Inspections;

SELECT * FROM dbo.vw_ExpiringLicenses;
SELECT * FROM dbo.vw_ProgramPassRates;
SELECT * FROM dbo.vw_InstituteRevenue;
GO