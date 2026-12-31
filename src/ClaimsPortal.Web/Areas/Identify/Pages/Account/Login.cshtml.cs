using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClaimsPortal.Web.Areas.Identity.Pages.Account;




/// <summary>
/// Replaces Identity's built-in login page so that failed passwords count toward lockout.
/// (The built-in page passes lockoutOnFailure: false.)
/// </summary>
[AllowAnonymous]
public sealed partial class LoginModel(SignInManager<IdentityUser> signInManager, ILogger<LoginModel> logger) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string? ReturnUrl { get; private set; }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await signInManager.PasswordSignInAsync(
            Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            LogSignedIn(logger);

            // Only ever redirect back to a page on THIS site (prevents "open redirect" attacks).
            var target = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Content("~/");
            return LocalRedirect(target);
        }

        if (result.IsLockedOut)
        {
            LogLockedOut(logger);
            ModelState.AddModelError(string.Empty, "This account is locked after too many failed attempts. Try again in 15 minutes.");
            return Page();
        }

        // Same message whether the email or the password was wrong, so attackers can't discover which emails exist.
        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return Page();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "User signed in")]
    private static partial void LogSignedIn(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Account locked out after failed sign-in attempts")]
    private static partial void LogLockedOut(ILogger logger);
}

public sealed class LoginInput
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}