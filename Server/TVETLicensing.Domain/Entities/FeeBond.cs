namespace TVETLicensing.Domain.Entities;

public sealed class FeeBond
{
    public int FeeBondId { get; private set; }
    public string BondNumber { get; private set; } = string.Empty;
    public int InstituteProgramId { get; private set; }
    public DateOnly BondDate { get; private set; }
    public decimal Amount { get; private set; }
    public string? Description { get; private set; }
    public int? CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    public InstituteProgram InstituteProgram { get; private set; } = null!;

    private FeeBond() { }

    public FeeBond(string bondNumber, int instituteProgramId, DateOnly bondDate, decimal amount, string? description, int? createdByUserId)
    {
        Update(bondNumber, instituteProgramId, bondDate, amount, description);
        CreatedByUserId = createdByUserId;
    }

    public void Update(string bondNumber, int instituteProgramId, DateOnly bondDate, decimal amount, string? description)
    {
        if (string.IsNullOrWhiteSpace(bondNumber))
            throw new ArgumentException("Bond number is required.", nameof(bondNumber));
        if (instituteProgramId <= 0)
            throw new ArgumentOutOfRangeException(nameof(instituteProgramId));
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Bond amount must be positive.");

        BondNumber = bondNumber.Trim();
        InstituteProgramId = instituteProgramId;
        BondDate = bondDate;
        Amount = amount;
        Description = description?.Trim();
    }
}
