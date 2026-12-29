using System.Data;
using ClaimsPortal.Application.Claims;
using ClaimsPortal.Domain.Claims;
using ClaimsPortal.Infrastructure.Persistence;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ClaimsPortal.Infrastructure.Claims;




/// <summary>SQL Server version of <see cref="IClaimRepository"/>, using stored procedures.</summary>
public sealed class ClaimRepository(IOptions<DatabaseOptions> options) : IClaimRepository
{
    // Custom error numbers thrown by dbo.Claim_File (see migration 0003).
    private const int FirstRuleError = 50001;
    private const int LastRuleError = 50003;

    private readonly string _connectionString = options.Value.ConnectionString;


    public async Task<FiledClaim> FileAsync(FileClaimCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var parameters = new DynamicParameters();
        parameters.Add("@PolicyId", command.PolicyId, DbType.Int32);
        parameters.Add("@VehicleId", command.VehicleId, DbType.Int32);
        parameters.Add("@LossDate", command.LossDate.ToDateTime(TimeOnly.MinValue), DbType.Date);
        parameters.Add("@LossLocation", command.LossLocation, DbType.String, size: 200);
        parameters.Add("@Description", command.Description, DbType.String, size: 2000);
        parameters.Add("@InjuriesReported", command.InjuriesReported, DbType.Boolean);
        parameters.Add("@EstimatedAmount", command.EstimatedAmount, DbType.Decimal, precision: 12, scale: 2);

        var sqlCommand = new CommandDefinition(
            "dbo.Claim_File",
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            var row = await connection.QuerySingleAsync<FiledClaimRow>(sqlCommand);

            if (!ClaimNumber.TryParse(row.ClaimNumber, out var claimNumber) || claimNumber is null)
            {
                throw new InvalidOperationException($"Database returned an invalid claim number '{row.ClaimNumber}'.");
            }

            return new FiledClaim(row.ClaimId, claimNumber);
        }
        catch (SqlException ex) when (ex.Number is >= FirstRuleError and <= LastRuleError)
        {
            throw new ClaimRuleViolationException(ex.Message, ex);
        }
    }

    public async Task<ClaimDetails?> GetByNumberAsync(ClaimNumber claimNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claimNumber);

        var parameters = new DynamicParameters();
        parameters.Add("@ClaimNumber", claimNumber.Value, DbType.AnsiString, size: 20);

        var sqlCommand = new CommandDefinition(
            "dbo.Claim_GetByNumber",
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await using var connection = new SqlConnection(_connectionString);
        var row = await connection.QuerySingleOrDefaultAsync<ClaimDetailsRow>(sqlCommand);

        if (row is null)
        {
            return null;
        }

        var status = (ClaimStatus)row.Status;
        if (!Enum.IsDefined(status))
        {
            throw new InvalidOperationException($"Claim {claimNumber} has unknown status {row.Status}.");
        }

        return new ClaimDetails(
            claimNumber,
            status,
            DateOnly.FromDateTime(row.LossDate),
            row.LossLocation,
            row.Description,
            row.InjuriesReported,
            row.EstimatedAmount,
            DateTime.SpecifyKind(row.SubmittedAtUtc, DateTimeKind.Utc),
            row.PolicyNumber,
            $"{row.ModelYear} {row.Make} {row.Model}");
    }


    /// <summary>The exact shape of the row the procedure returns.</summary>
    private sealed record FiledClaimRow(int ClaimId, string ClaimNumber);

    /// <summary>The exact shape of the row Claim_GetByNumber returns. C# types must match the SQL types.</summary>
    private sealed record ClaimDetailsRow(
        string ClaimNumber,
        byte Status,
        DateTime LossDate,
        string LossLocation,
        string Description,
        bool InjuriesReported,
        decimal? EstimatedAmount,
        DateTime SubmittedAtUtc,
        string PolicyNumber,
        short ModelYear,
        string Make,
        string Model);
}