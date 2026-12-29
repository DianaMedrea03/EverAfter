using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using EverAfter.Web.Data;

namespace EverAfter.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginInput input)
    {
        var user = await _userManager.FindByEmailAsync(
            input.Email.Trim());

        if (user == null ||
            !await _userManager.IsInRoleAsync(user, "Miri"))
        {
            return Unauthorized(
                "Date de autentificare incorecte sau acces nepermis.");
        }

        _signInManager.AuthenticationScheme =
            IdentityConstants.BearerScheme;

        var result = await _signInManager.PasswordSignInAsync(
            user,
            input.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Unauthorized(
                "Date de autentificare incorecte sau acces nepermis.");
        }

        return new EmptyResult();
    }

    [Authorize(Policy = "DoarMiriMobile")]
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Unauthorized();
        }

        if (!await _userManager.IsInRoleAsync(user, "Miri"))
        {
            return Forbid(IdentityConstants.BearerScheme);
        }

        return Ok(new
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = "Miri"
        });
    }
}

public class LoginInput
{
    [Required(ErrorMessage = "Introduceți adresa de email.")]
    [EmailAddress(ErrorMessage = "Adresa de email nu este validă.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Introduceți parola.")]
    public string Password { get; set; } = string.Empty;
}