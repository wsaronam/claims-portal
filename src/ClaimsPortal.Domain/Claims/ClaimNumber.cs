using System.Globalization;
using System.Text.RegularExpressions;


namespace ClaimsPortal.Domain.Claims;




/// <summary>
/// A claim's public reference number, e.g. AUT-2026-000123.
/// It can never exist in an invalid format.
/// </summary>
public sealed partial record ClaimNumber
{
    private const string Prefix = "AUT";
    public string Value { get; }
    private ClaimNumber(string value) => Value = value;


    /// <summary>Builds a new claim number from the year and a counter.</summary>
    public static ClaimNumber Create(int year, long sequence)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 2000);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9999);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sequence);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(sequence, 999_999);

        return new ClaimNumber(string.Create(CultureInfo.InvariantCulture, $"{Prefix}-{year}-{sequence:D6}"));
    }

    /// <summary>Checks text a user typed. Returns false instead of crashing if it's wrong.</summary>
    public static bool TryParse(string? input, out ClaimNumber? claimNumber)
    {
        claimNumber = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var normalized = input.Trim().ToUpperInvariant();
        if (!Format().IsMatch(normalized))
        {
            return false;
        }

        claimNumber = new ClaimNumber(normalized);
        return true;
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"^AUT-\d{4}-\d{6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex Format();
}