namespace TVETLicensing.Domain.Entities;

public sealed class InstituteProgram
{
    public int InstituteProgramId { get; private set; }
    public int InstituteId { get; private set; }
    public int ProgramId { get; private set; }
    public DateOnly LicenseDate { get; private set; }
    public DateOnly? ExpiryDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Institute Institute { get; private set; } = null!;
    public TrainingProgram Program { get; private set; } = null!;
    public ICollection<Enrollment> Enrollments { get; private set; } = new List<Enrollment>();
    public ICollection<FeeBond> FeeBonds { get; private set; } = new List<FeeBond>();

    private InstituteProgram() { }

    public InstituteProgram(int instituteId, int programId, DateOnly licenseDate, DateOnly? expiryDate)
    {
        if (instituteId <= 0) throw new ArgumentOutOfRangeException(nameof(instituteId));
        if (programId <= 0) throw new ArgumentOutOfRangeException(nameof(programId));
        ValidateDates(licenseDate, expiryDate);

        InstituteId = instituteId;
        ProgramId = programId;
        LicenseDate = licenseDate;
        ExpiryDate = expiryDate;
        IsActive = true;
    }

    public void Update(DateOnly licenseDate, DateOnly? expiryDate, bool isActive)
    {
        ValidateDates(licenseDate, expiryDate);
        LicenseDate = licenseDate;
        ExpiryDate = expiryDate;
        IsActive = isActive;
    }

    private static void ValidateDates(DateOnly licenseDate, DateOnly? expiryDate)
    {
        if (expiryDate.HasValue && expiryDate.Value <= licenseDate)
            throw new ArgumentException("License expiry date cannot be earlier than license date.", nameof(expiryDate));
    }
}
