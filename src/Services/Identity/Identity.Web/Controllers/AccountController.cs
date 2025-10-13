using System.ComponentModel.DataAnnotations;
using Identity.Domain.Entities;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ILogger<AccountController> logger
    )
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _roleManager = roleManager;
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
        if (user == null || user.Status == Domain.Enums.UserStatus.Disabled 
            || user.Status == Domain.Enums.UserStatus.Deleted 
            || user.Status == Domain.Enums.UserStatus.Locked)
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
    public async Task<IActionResult> Logout(string? returnUrl = null, string? mode = null)
    {
        await _signInManager.SignOutAsync();

        Response.Cookies.Append(
            ".AspNetCore.Identity.Application",
            "",
            new CookieOptions
            {
                Expires = DateTimeOffset.UnixEpoch,
                SameSite = SameSiteMode.None,
                Secure = true,
                HttpOnly = true,
                Path = "/",
            }
        );

        if (mode == "redirect")
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        return Ok(new { message = "Logged out" });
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

        // Create user based on user type using TPT inheritance
        ApplicationUser user;
        var userId = Guid.NewGuid();

        try
        {
            switch (model.UserType.ToLowerInvariant())
            {
                case "teacher":
                    user = Teacher.Create(
                        userId,
                        model.Email,
                        model.Email, // Use email as username
                        model.FirstName,
                        model.LastName,
                        model.Bio,
                        model.Specialization
                    );
                    break;
                case "student":
                    if (!model.DateOfBirth.HasValue)
                    {
                        ModelState.AddModelError(
                            nameof(model.DateOfBirth),
                            "Date of birth is required for students"
                        );
                        return View(model);
                    }
                    user = Student.Create(
                        userId,
                        model.Email,
                        model.Email, // Use email as username
                        model.FirstName,
                        model.LastName,
                        model.DateOfBirth.Value.ToUniversalTime(),
                        model.Bio,
                        model.Major
                    );
                    break;
                default:
                    ModelState.AddModelError(nameof(model.UserType), "Invalid user type");
                    return View(model);
            }

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Normalize role name from user type
                var roleName =
                    model.UserType.Equals("teacher", StringComparison.OrdinalIgnoreCase) ? "Teacher"
                    : model.UserType.Equals("student", StringComparison.OrdinalIgnoreCase)
                        ? "Student"
                    : string.Empty;

                if (string.IsNullOrEmpty(roleName))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Invalid user type for role assignment."
                    );
                    await _userManager.DeleteAsync(user);
                    return View(model);
                }

                // Ensure role exists
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var createRole = await _roleManager.CreateAsync(
                        new ApplicationRole
                        {
                            Id = Guid.NewGuid(),
                            Name = roleName,
                            NormalizedName = roleName.ToUpper(),
                        }
                    );
                    if (!createRole.Succeeded)
                    {
                        _logger.LogError(
                            "Failed to create role {Role}: {Errors}",
                            roleName,
                            string.Join(", ", createRole.Errors.Select(e => e.Description))
                        );
                        await _userManager.DeleteAsync(user);
                        ModelState.AddModelError(
                            string.Empty,
                            "Failed to prepare role. Please try again."
                        );
                        return View(model);
                    }
                }

                // Add user to role (creates AspNetUserRoles row)
                var roleResult = await _userManager.AddToRoleAsync(user, roleName);
                if (!roleResult.Succeeded)
                {
                    _logger.LogError(
                        "Failed to add user {Email} to role {Role}: {Errors}",
                        model.Email,
                        roleName,
                        string.Join(", ", roleResult.Errors.Select(e => e.Description))
                    );
                    await _userManager.DeleteAsync(user);
                    ModelState.AddModelError(
                        string.Empty,
                        "Failed to assign role. Please try again."
                    );
                    return View(model);
                }

                _logger.LogInformation(
                    "User {Email} created with role {Role}.",
                    model.Email,
                    roleName
                );

                await _signInManager.SignInAsync(user, isPersistent: false);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Login", "Account");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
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
    [Required(ErrorMessage = "Vui lòng nhập email")]
    public required string Email { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    public required string Password { get; set; }
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    public required string Password { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lại mật khẩu")]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public required string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên")]
    [StringLength(50, ErrorMessage = "Tên không được vượt quá 50 ký tự")]
    public required string FirstName { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ")]
    [StringLength(50, ErrorMessage = "Họ không được vượt quá 50 ký tự")]
    public required string LastName { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại tài khoản")]
    public required string UserType { get; set; } // "teacher" or "student"

    // Optional fields for both types
    [StringLength(500, ErrorMessage = "Bio cannot be more than 500 characters")]
    public string? Bio { get; set; } = "Tell us a bit about yourself...";

    // Teacher-specific fields
    [StringLength(100, ErrorMessage = "Specialization cannot be more than 100 characters")]
    public string? Specialization { get; set; } = "General Education";

    // Student-specific fields
    public DateTime? DateOfBirth { get; set; } = new DateTime(2000, 1, 1);

    [StringLength(100, ErrorMessage = "Major cannot be more than 100 characters")]
    public string? Major { get; set; } = "STEM";
}

public class ConsentViewModel
{
    public required string ApplicationName { get; set; }
    public required string Scope { get; set; }
    public string? ReturnUrl { get; set; }
    public string[] RequestedScopes { get; set; } = Array.Empty<string>();
    public bool Accept { get; set; }
}
