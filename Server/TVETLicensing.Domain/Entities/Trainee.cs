namespace TVETLicensing.Domain.Entities;

public sealed class Trainee
{
    public int TraineeId { get; private set; }
    public string? NationalNo { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string? Address { get; private set; }
    public string? Phone { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    public ICollection<Enrollment> Enrollments { get; private set; } = new List<Enrollment>();

    private Trainee() { }

    public Trainee(string? nationalNo, string fullName, string? address, string? phone)
    {
        Update(nationalNo, fullName, address, phone);
    }

    public void Update(string? nationalNo, string fullName, string? address, string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Trainee full name is required.", nameof(fullName));

        NationalNo = string.IsNullOrWhiteSpace(nationalNo) ? null : nationalNo.Trim();
        FullName = fullName.Trim();
        Address = address?.Trim();
        Phone = phone?.Trim();
    }
}
