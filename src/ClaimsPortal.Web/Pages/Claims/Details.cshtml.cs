using ClaimsPortal.Application.Claims;
using ClaimsPortal.Domain.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClaimsPortal.Web.Pages.Claims;




public sealed class DetailsModel(IClaimRepository claims) : PageModel
{
    /// <summary>The claim number from the search box, e.g. /Claims/Details?number=AUT-2026-000001</summary>
    [BindProperty(SupportsGet = true)]
    public string? Number { get; set; }

    public ClaimDetails? Claim { get; private set; }

    public bool Searched { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(Number))
        {
            return;
        }

        Searched = true;

        if (!ClaimNumber.TryParse(Number, out var claimNumber) || claimNumber is null)
        {
            ModelState.AddModelError(nameof(Number), "Claim numbers look like AUT-2026-000123.");
            return;
        }

        Claim = await claims.GetByNumberAsync(claimNumber, cancellationToken);
    }
}