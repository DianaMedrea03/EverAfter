using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EverAfter.Web.Data;

namespace EverAfter.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<LoginModel> _logger;

    public LoginModel(
        SignInManager<ApplicationUser> signInManager,
        ILogger<LoginModel> logger)
    {
        _signInManager = signInManager;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = default!;

    public string? ReturnUrl { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Introduceți adresa de email.")]
        [EmailAddress(ErrorMessage = "Introduceți o adresă de email validă.")]
        [Display(Name = "Adresă de email")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Introduceți parola.")]
        [DataType(DataType.Password)]
        [Display(Name = "Parolă")]
        public string Password { get; set; } = default!;

        [Display(Name = "Ține-mă minte")]
        public bool RememberMe { get; set; }
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(ErrorMessage))
        {
            ModelState.AddModelError(string.Empty, ErrorMessage);
        }

        ReturnUrl = Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Content("~/");

        await HttpContext.SignOutAsync(
            IdentityConstants.ExternalScheme);
    }

    public async Task<IActionResult> OnPostAsync(
        string? returnUrl = null)
    {
        returnUrl = Url.IsLocalUrl(returnUrl)
            ? returnUrl!
            : Url.Content("~/");

        ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Verificarea datelor de autentificare
        var result = await _signInManager.PasswordSignInAsync(
            Input.Email,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            _logger.LogInformation(
                "Utilizatorul s-a autentificat cu succes.");

            return LocalRedirect(returnUrl);
        }

        // Autentificare cu doi factori
        if (result.RequiresTwoFactor)
        {
            return RedirectToPage("./LoginWith2fa",
                new
                {
                    ReturnUrl = returnUrl,
                    RememberMe = Input.RememberMe
                });
        }

        // Verificarea blocarii contului
        if (result.IsLockedOut)
        {
            _logger.LogWarning("Contul utilizatorului este blocat.");

            return RedirectToPage("./Lockout");
        }

        // Date de autentificare incorecte
        ModelState.AddModelError(string.Empty,
            "Adresa de email sau parola este incorectă.");

        return Page();
    }
}