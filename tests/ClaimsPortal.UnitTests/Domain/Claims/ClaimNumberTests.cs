using ClaimsPortal.Domain.Claims;

namespace ClaimsPortal.UnitTests.Domain.Claims;



public sealed class ClaimNumberTests
{
    [Fact]
    public void Create_PadsSequenceToSixDigits()
    {
        var number = ClaimNumber.Create(2026, 123);

        Assert.Equal("AUT-2026-000123", number.Value);
    }


    [Theory]
    [InlineData(1999, 1)]
    [InlineData(2026, 0)]
    [InlineData(2026, -5)]
    [InlineData(2026, 1_000_000)]
    public void Create_RejectsOutOfRangeValues(int year, long sequence)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ClaimNumber.Create(year, sequence));
    }


    [Theory]
    [InlineData("AUT-2026-000123")]
    [InlineData("  aut-2026-000123  ")] // users type lowercase and extra spaces
    public void TryParse_AcceptsValidInput_AndNormalizes(string input)
    {
        var ok = ClaimNumber.TryParse(input, out var number);

        Assert.True(ok);
        Assert.Equal("AUT-2026-000123", number!.Value);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("AUT-26-123")]
    [InlineData("HOM-2026-000123")]
    [InlineData("AUT-2026-000123; DROP TABLE Claims")]
    public void TryParse_RejectsInvalidInput(string? input)
    {
        Assert.False(ClaimNumber.TryParse(input, out var number));
        Assert.Null(number);
    }


    [Fact]
    public void TwoClaimNumbersWithSameValue_AreEqual()
    {
        Assert.Equal(ClaimNumber.Create(2026, 7), ClaimNumber.Create(2026, 7));
    }
}