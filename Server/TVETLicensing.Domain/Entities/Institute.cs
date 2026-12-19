using System.ComponentModel.DataAnnotations;

namespace TVETLicensing.Domain.Entities;

public sealed class Institute
{
    public int InstituteId { get; private set; }
    public string LicenseNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string ManagerName { get; private set; } = string.Empty;
    public string? Address { get; private set; }
    public string? Phone { get; private set; }
    public DateOnly LicenseIssueDate { get; private set; }
    public DateOnly LicenseExpiryDate { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? Notes { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    public ICollection<Trainer> Trainers { get; private set; } = new List<Trainer>();
    public ICollection<InstituteProgram> InstitutePrograms { get; private set; } = new List<InstituteProgram>();

    private Institute() { }

    public Institute(
        string licenseNumber,
        string name,
        string managerName,
        string? address,
        string? phone,
        DateOnly licenseIssueDate,
        DateOnly licenseExpiryDate,
        string? notes)
    {
        Update(licenseNumber, name, managerName, address, phone, licenseIssueDate, licenseExpiryDate, notes, true);
    }

    public void Update(
        string licenseNumber,
        string name,
        string managerName,
        string? address,
        string? phone,
        DateOnly licenseIssueDate,
        DateOnly licenseExpiryDate,
        string? notes,
        bool isActive)
    {
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("License number is required.", nameof(licenseNumber));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Institute name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(managerName))
            throw new ArgumentException("Manager name is required.", nameof(managerName));
        if (licenseExpiryDate <= licenseIssueDate)
            throw new ArgumentException("License expiry date cannot be earlier than issue date.");
      
        LicenseNumber = licenseNumber.Trim();
        Name = name.Trim();
        ManagerName = managerName.Trim();
        Address = address?.Trim();
        Phone = phone?.Trim();
        LicenseIssueDate = licenseIssueDate;
        LicenseExpiryDate = licenseExpiryDate;
        Notes = notes?.Trim();
        IsActive = isActive;
    }
}
