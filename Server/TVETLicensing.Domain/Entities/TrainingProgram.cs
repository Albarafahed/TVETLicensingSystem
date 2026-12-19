namespace TVETLicensing.Domain.Entities;

public sealed class TrainingProgram
{
    public int ProgramId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string ProgramType { get; private set; } = string.Empty;
    public decimal DurationHours { get; private set; }
    public DateOnly? StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<InstituteProgram> InstitutePrograms { get; private set; } = new List<InstituteProgram>();

    private TrainingProgram() { }

    public TrainingProgram(string name, string programType, decimal durationHours, DateOnly? startDate, DateOnly? endDate)
    {
        Update(name, programType, durationHours, startDate, endDate, true);
    }

    public void Update(string name, string programType, decimal durationHours, DateOnly? startDate, DateOnly? endDate, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Program name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(programType)) throw new ArgumentException("Program type is required.", nameof(programType));
        if (durationHours <= 0) throw new ArgumentOutOfRangeException(nameof(durationHours), "Duration hours must be positive.");
        if (startDate.HasValue && endDate.HasValue && endDate < startDate)
            throw new ArgumentException("End date cannot be earlier than start date.");

        Name = name.Trim();
        ProgramType = programType.Trim();
        DurationHours = durationHours;
        StartDate = startDate;
        EndDate = endDate;
        IsActive = isActive;
    }
}
