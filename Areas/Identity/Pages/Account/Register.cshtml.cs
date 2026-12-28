using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using EverAfter.Web.Data;

namespace EverAfter.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IEmailSender _emailSender;
    private readonly EverAfterIdentityContext _context;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        EverAfterIdentityContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; } = default!;

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Introduceți prenumele.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Prenumele trebuie să conțină între 2 și 50 de caractere.")]
        [Display(Name = "Prenume")]
        public string FirstName { get; set; } = default!;

        [Required(ErrorMessage = "Introduceți numele.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Numele trebuie să conțină între 2 și 50 de caractere.")]
        [Display(Name = "Nume")]
        public string LastName { get; set; } = default!;

        [Required(ErrorMessage = "Introduceți adresa de email.")]
        [EmailAddress(ErrorMessage = "Introduceți o adresă de email validă.")]
        [Display(Name = "Adresă de email")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Introduceți parola.")]
        [StringLength(100,
            ErrorMessage = "Parola trebuie să conțină între {2} și {1} caractere.",
            MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Parolă")]
        public string Password { get; set; } = default!;

        [Required(ErrorMessage = "Confirmați parola.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmă parola")]
        [Compare("Password",
            ErrorMessage = "Parolele introduse nu coincid.")]
        public string ConfirmPassword { get; set; } = default!;
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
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

        var user = new ApplicationUser
        {
            FirstName = Input.FirstName.Trim(),
            LastName = Input.LastName.Trim(),
            UserName = Input.Email,
            Email = Input.Email
        };

        await using (var transaction =
            await _context.Database.BeginTransactionAsync())
        {
            var result = await _userManager.CreateAsync(
                user, Input.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    var message = error.Code switch
                    {
                        "DuplicateUserName" =>
                            "Există deja un cont cu această adresă de email.",

                        "DuplicateEmail" =>
                            "Există deja un cont cu această adresă de email.",

                        "PasswordRequiresDigit" =>
                            "Parola trebuie să conțină cel puțin o cifră.",

                        "PasswordRequiresUpper" =>
                            "Parola trebuie să conțină cel puțin o literă mare.",

                        "PasswordRequiresLower" =>
                            "Parola trebuie să conțină cel puțin o literă mică.",

                        "PasswordRequiresNonAlphanumeric" =>
                            "Parola trebuie să conțină cel puțin un caracter special.",

                        "PasswordTooShort" =>
                            "Parola trebuie să conțină cel puțin 6 caractere.",

                        "InvalidUserName" =>
                            "Adresa de email nu este validă.",

                        _ => "Contul nu a putut fi creat."
                    };

                    ModelState.AddModelError(string.Empty, message);
                }

                return Page();
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user, "Miri");

            if (!roleResult.Succeeded)
            {
                ModelState.AddModelError(string.Empty,
                    "Nu s-a putut atribui rolul utilizatorului.");

                return Page();
            }

            await transaction.CommitAsync();
        }

        _logger.LogInformation("A fost creat un cont nou.");

        if (_userManager.Options.SignIn.RequireConfirmedAccount)
        {
            var userId = await _userManager.GetUserIdAsync(user);

            var code = await _userManager
                .GenerateEmailConfirmationTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(code));

            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new
                {
                    area = "Identity",
                    userId,
                    code,
                    returnUrl
                },
                protocol: Request.Scheme)!;

            await _emailSender.SendEmailAsync(
                Input.Email,
                "Confirmă contul EverAfter",
                $"Confirmă contul <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>apăsând aici</a>.");

            return RedirectToPage("RegisterConfirmation",
                new { email = Input.Email, returnUrl });
        }

        await _signInManager.SignInAsync(
            user, isPersistent: false);

        return LocalRedirect(returnUrl);
    }
}