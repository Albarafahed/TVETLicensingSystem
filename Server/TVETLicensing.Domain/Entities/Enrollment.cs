namespace TVETLicensing.Domain.Entities;

public sealed class Enrollment
{
    public int EnrollmentId { get; private set; }
    public int TraineeId { get; private set; }
    public int InstituteProgramId { get; private set; }
    public DateOnly EnrollmentDate { get; private set; }
    public DateOnly? CompletionDate { get; private set; }
    public int AttendedHours { get; private set; }
    public string Status { get; private set; } = "Active";
    public DateOnly? WithdrawnDate { get; private set; }
    public string? WithdrawalReason { get; private set; }

    public Trainee Trainee { get; private set; } = null!;
    public InstituteProgram InstituteProgram { get; private set; } = null!;
    public Certificate? Certificate { get; private set; }

    private Enrollment() { }

    public Enrollment(
        int traineeId,
        int instituteProgramId,
        DateOnly enrollmentDate,
        DateOnly? completionDate,
        int attendedHours,
        string status = "Active",
        DateOnly? withdrawnDate = null,
        string? withdrawalReason = null)
    {
        Update(traineeId, instituteProgramId, enrollmentDate, completionDate, attendedHours, status, withdrawnDate, withdrawalReason);
    }

    public void Update(
        int traineeId,
        int instituteProgramId,
        DateOnly enrollmentDate,
        DateOnly? completionDate,
        int attendedHours,
        string status,
        DateOnly? withdrawnDate = null,
        string? withdrawalReason = null)
    {
        if (traineeId <= 0) throw new ArgumentOutOfRangeException(nameof(traineeId));
        if (instituteProgramId <= 0) throw new ArgumentOutOfRangeException(nameof(instituteProgramId));
        if (attendedHours < 0) throw new ArgumentOutOfRangeException(nameof(attendedHours));

        var normalizedStatus = status?.Trim() ?? "Active";
        if (normalizedStatus is not ("Active" or "Completed" or "Withdrawn"))
            throw new ArgumentException("Invalid enrollment status.", nameof(status));
        if (completionDate.HasValue && completionDate.Value < enrollmentDate)
            throw new ArgumentException("Completion date cannot be earlier than enrollment date.", nameof(completionDate));
        if (normalizedStatus == "Completed" && !completionDate.HasValue)
            throw new ArgumentException("A completed enrollment requires a completion date.", nameof(completionDate));

        var reason = string.IsNullOrWhiteSpace(withdrawalReason) ? null : withdrawalReason.Trim();

        if (normalizedStatus == "Withdrawn")
        {
            if (!withdrawnDate.HasValue)
                throw new ArgumentException("A withdrawn enrollment requires a withdrawal date.", nameof(withdrawnDate));
            if (withdrawnDate.Value < enrollmentDate)
                throw new ArgumentException("Withdrawal date cannot be earlier than enrollment date.", nameof(withdrawnDate));
            if (reason is { Length: > 250 })
                throw new ArgumentException("Withdrawal reason cannot exceed 250 characters.", nameof(withdrawalReason));
        }
        else
        {
            // Withdrawal details only make sense for withdrawn enrollments.
            withdrawnDate = null;
            reason = null;
        }

        TraineeId = traineeId;
        InstituteProgramId = instituteProgramId;
        EnrollmentDate = enrollmentDate;
        CompletionDate = completionDate;
        AttendedHours = attendedHours;
        Status = normalizedStatus;
        WithdrawnDate = withdrawnDate;
        WithdrawalReason = reason;
    }
}
