using System.Security.Claims;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace Identity.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ILogger<AccountController> logger
    )
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        // Clear existing external cookie
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false
        );

        if (result.Succeeded)
        {
            _logger.LogInformation("User {Email} logged in.", model.Email);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("User {Email} account locked out.", model.Email);
            ModelState.AddModelError(string.Empty, "Account locked out.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Logout(string? returnUrl = null)
    {
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User logged out.");

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            // Full = model.FirstName,
            // LastName = model.LastName
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            _logger.LogInformation(
                "User {Email} created a new account with password.",
                model.Email
            );

            await _signInManager.SignInAsync(user, isPersistent: false);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Consent(string? returnUrl = null)
    {
        // Try to get OpenIddict request from query parameters
        var clientId = HttpContext.Request.Query["client_id"].FirstOrDefault();
        var scope = HttpContext.Request.Query["scope"].FirstOrDefault();
        var redirectUri = HttpContext.Request.Query["redirect_uri"].FirstOrDefault();

        if (string.IsNullOrEmpty(clientId))
        {
            _logger.LogWarning("Consent page accessed without client_id parameter");
            return RedirectToAction("Index", "Home");
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            var currentUrl = $"{Request.Path}{Request.QueryString}";
            return RedirectToAction("Login", new { returnUrl = currentUrl });
        }

        var model = new ConsentViewModel
        {
            ApplicationName = clientId,
            Scope = scope ?? string.Empty,
            ReturnUrl = $"/connect/authorize{Request.QueryString}",
            RequestedScopes = (scope ?? string.Empty).Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            ),
        };

        _logger.LogInformation(
            "Displaying consent page for client: {ClientId}, user: {UserId}",
            clientId,
            user.Id
        );
        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Consent(ConsentViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login");
        }

        if (model.Accept)
        {
            // User accepted, redirect back to authorization endpoint with consent granted
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                // Add consent granted parameter to prevent consent loop
                var consentGrantedUrl = model.ReturnUrl.Contains("?")
                    ? $"{model.ReturnUrl}&consent_granted=true"
                    : $"{model.ReturnUrl}?consent_granted=true";

                _logger.LogInformation(
                    "User {UserId} granted consent, redirecting back to: {ReturnUrl}",
                    user.Id,
                    consentGrantedUrl
                );
                return Redirect(consentGrantedUrl);
            }
        }
        else
        {
            // User denied consent - need to redirect back with error
            var clientId = HttpContext.Request.Form["client_id"].FirstOrDefault();
            var redirectUri = HttpContext.Request.Form["redirect_uri"].FirstOrDefault();

            if (!string.IsNullOrEmpty(redirectUri))
            {
                var errorUrl =
                    $"{redirectUri}?error=access_denied&error_description=The+user+denied+the+request";
                _logger.LogInformation(
                    "User {UserId} denied consent, redirecting to: {ErrorUrl}",
                    user.Id,
                    errorUrl
                );
                return Redirect(errorUrl);
            }
        }

        _logger.LogWarning("Consent flow completed but no valid redirect URL found");
        return RedirectToAction("Index", "Home");
    }
}

// ViewModels
public class LoginViewModel
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string ConfirmPassword { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}

public class ConsentViewModel
{
    public required string ApplicationName { get; set; }
    public required string Scope { get; set; }
    public string? ReturnUrl { get; set; }
    public string[] RequestedScopes { get; set; } = Array.Empty<string>();
    public bool Accept { get; set; }
}
