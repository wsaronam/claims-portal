namespace ClaimsPortal.Application.Claims;




/// <summary>
/// Thrown when a claim breaks a business rule, such as a loss date in the future.
/// The message is safe to show to the user.
/// </summary>
public sealed class ClaimRuleViolationException : Exception
{
    public ClaimRuleViolationException()
    {
    }

    public ClaimRuleViolationException(string message)
        : base(message)
    {
    }

    public ClaimRuleViolationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}