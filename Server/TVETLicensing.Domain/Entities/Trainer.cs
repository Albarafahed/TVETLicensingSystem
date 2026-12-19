namespace TVETLicensing.Domain.Entities;

public sealed class Trainer
{
    public int TrainerId { get; private set; }
    public int InstituteId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Qualification { get; private set; } = string.Empty;
    public DateOnly? GraduationDate { get; private set; }
    public string? Phone { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Institute Institute { get; private set; } = null!;

    private Trainer() { }

    public Trainer(int instituteId, string fullName, string qualification, DateOnly? graduationDate, string? phone)
    {
        Update(instituteId, fullName, qualification, graduationDate, phone, true);
    }

    public void Update(int instituteId, string fullName, string qualification, DateOnly? graduationDate, string? phone, bool isActive)
    {
        if (instituteId <= 0) throw new ArgumentOutOfRangeException(nameof(instituteId));
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Trainer name is required.", nameof(fullName));
        if (string.IsNullOrWhiteSpace(qualification)) throw new ArgumentException("Qualification is required.", nameof(qualification));

        InstituteId = instituteId;
        FullName = fullName.Trim();
        Qualification = qualification.Trim();
        GraduationDate = graduationDate;
        Phone = phone?.Trim();
        IsActive = isActive;
    }
}
