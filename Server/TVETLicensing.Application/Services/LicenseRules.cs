using TVETLicensing.Application.Exceptions;
using TVETLicensing.Domain.Entities;

namespace TVETLicensing.Application.Services;

/// <summary>Shared licensing rules used by enrollment, certificate and fee-bond services.</summary>
public static class LicenseRules
{
    /// <summary>Minimum share of the program hours a trainee must attend before a "Passed" certificate can be issued.</summary>
    public const decimal MinAttendanceRatio = 0.90m;

    public static void EnsureProgramLicenseIsValid(InstituteProgram program, DateOnly today)
    {
        if (!program.IsActive)
            throw new ConflictException("The institute program license is inactive.");
        if (program.ExpiryDate.HasValue && program.ExpiryDate.Value < today)
            throw new ConflictException("The institute program license has expired.");
    }

    public static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
