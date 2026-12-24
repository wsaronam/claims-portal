using System.ComponentModel.DataAnnotations;
using ClaimsPortal.Application.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClaimsPortal.Web.Pages.Claims;




public sealed partial class FileModel(IClaimRepository claims, ILogger<FileModel> logger) : PageModel
{
    [BindProperty]
    public FileClaimInput Input { get; set; } = new();

    [TempData]
    public string? FiledClaimNumber { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var command = new FileClaimCommand(
            Input.PolicyId,
            Input.VehicleId,
            DateOnly.FromDateTime(Input.LossDate!.Value),
            Input.LossLocation,
            Input.Description,
            Input.InjuriesReported,
            Input.EstimatedAmount);

        try
        {
            var filed = await claims.FileAsync(command, cancellationToken);

            LogClaimFiled(logger, filed.ClaimNumber.Value, Input.PolicyId);

            FiledClaimNumber = filed.ClaimNumber.Value;
            return RedirectToPage();
        }
        catch (ClaimRuleViolationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }

    // High-performance logging: the code for this method is generated at compile time.
    [LoggerMessage(Level = LogLevel.Information, Message = "Claim {ClaimNumber} filed for policy {PolicyId}")]
    private static partial void LogClaimFiled(ILogger logger, string claimNumber, int policyId);
}

/// <summary>What the form sends. The attributes are the validation rules.</summary>
public sealed class FileClaimInput
{
    [Display(Name = "Policy ID")]
    [Range(1, int.MaxValue, ErrorMessage = "Enter your policy ID.")]
    public int PolicyId { get; set; }

    [Display(Name = "Vehicle ID")]
    [Range(1, int.MaxValue, ErrorMessage = "Enter the vehicle ID.")]
    public int VehicleId { get; set; }

    [Display(Name = "Date of loss")]
    [Required]
    [DataType(DataType.Date)]
    public DateTime? LossDate { get; set; }

    [Display(Name = "Where did it happen?")]
    [Required]
    [StringLength(200)]
    public string LossLocation { get; set; } = string.Empty;

    [Display(Name = "What happened?")]
    [Required]
    [StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Was anyone injured?")]
    public bool InjuriesReported { get; set; }

    [Display(Name = "Estimated repair cost (optional)")]
    [Range(typeof(decimal), "0", "9999999999")]
    [DataType(DataType.Currency)]
    public decimal? EstimatedAmount { get; set; }
}