namespace TVETLicensing.WinForms.UI;

/// <summary>Display formatting used by the cards and summaries.</summary>
public static class Fmt
{
    public const string DateFormat = "yyyy-MM-dd";
    public const string Empty = "---";

    public static string Date(DateOnly value) => value.ToString(DateFormat);
    public static string Date(DateOnly? value) => value.HasValue ? value.Value.ToString(DateFormat) : Empty;
    public static string Text(string? value) => string.IsNullOrWhiteSpace(value) ? Empty : value;
    public static DateTime ToDateTime(DateOnly value) => value.ToDateTime(TimeOnly.MinValue);
    public static DateOnly ToDateOnly(DateTime value) => DateOnly.FromDateTime(value);
    public static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
