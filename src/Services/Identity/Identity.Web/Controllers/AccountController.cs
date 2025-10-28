using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Identity.Application.Authentication.Commands.ProcessExternalLogin;
using Identity.Application.Common.Interfaces.Services;
using Identity.Application.Common.Models.Auth;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Infrastructure.Identity;
using MediatR;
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
    private readonly IEmailService _emailService;
    private readonly ILogger<AccountController> _logger;
    private readonly IMediator _mediator;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IEmailService emailService,
        ILogger<AccountController> logger,
        IMediator mediator
    )
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _roleManager = roleManager;
        _emailService = emailService;
        _logger = logger;
        _mediator = mediator;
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

        // Check if email is confirmed
        if (!await _userManager.IsEmailConfirmedAsync(user))
        {
            _logger.LogWarning("Login attempt with unconfirmed email: {Email}", model.Email);
            ModelState.AddModelError(string.Empty, 
                "Bạn cần xác nhận email trước khi đăng nhập. Vui lòng kiểm tra hộp thư và nhấn vào liên kết xác nhận.");
            
            // Provide option to resend confirmation email
            TempData["UnconfirmedEmail"] = model.Email;
            TempData["ShowResendOption"] = true;
            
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

                // Verify role exists 
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    _logger.LogError(
                        "Role {Role} does not exist! This indicates seeding failed during app startup. User registration cannot proceed.",
                        roleName
                    );
                    await _userManager.DeleteAsync(user);
                    ModelState.AddModelError(
                        string.Empty,
                        "System error: User role not available. Please contact administrator."
                    );
                    return View(model);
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

                // Generate email confirmation token
                var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                
                // Create confirmation callback URL
                var callbackUrl = Url.Action(
                    "ConfirmEmail", 
                    "Account",
                    new { userId = user.Id, code = emailToken },
                    protocol: Request.Scheme
                ) ?? throw new InvalidOperationException("Failed to generate confirmation URL");

                // Send email confirmation
                await _emailService.SendEmailConfirmationAsync(
                    user.Email!, 
                    emailToken, 
                    callbackUrl
                );

                _logger.LogInformation(
                    "Email confirmation sent to {Email}",
                    model.Email
                );

                // Redirect to email confirmation page 
                TempData["SuccessMessage"] = $"Tài khoản đã được tạo thành công! Vui lòng kiểm tra email {model.Email} để xác nhận tài khoản.";
                TempData["UserEmail"] = model.Email;
                
                return RedirectToAction("EmailConfirmationSent", "Account");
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

    /// <summary>
    /// Show email confirmation sent page
    /// </summary>
    [HttpGet]
    public IActionResult EmailConfirmationSent()
    {
        ViewBag.SuccessMessage = TempData["SuccessMessage"];
        ViewBag.UserEmail = TempData["UserEmail"];
        return View();
    }

    /// <summary>
    /// Confirm email address using token
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string userId, string code)
    {
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(code))
        {
            ViewBag.ErrorMessage = "Liên kết xác nhận email không hợp lệ.";
            return View("EmailConfirmationResult");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            ViewBag.ErrorMessage = "Không tìm thấy người dùng.";
            return View("EmailConfirmationResult");
        }

        if (user.EmailConfirmed)
        {
            ViewBag.SuccessMessage = "Email đã được xác nhận trước đó.";
            ViewBag.IsAlreadyConfirmed = true;
            return View("EmailConfirmationResult");
        }

        var result = await _userManager.ConfirmEmailAsync(user, code);
        if (result.Succeeded)
        {
            _logger.LogInformation("Email confirmed for user {Email}", user.Email);

            // Send welcome email after successful confirmation
            await _emailService.SendWelcomeEmailAsync(
                user.Email!,
                user.FirstName,
                user.Role.ToString()
            );

            ViewBag.SuccessMessage = "Email đã được xác nhận thành công! Bạn có thể đăng nhập ngay bây giờ.";
            ViewBag.UserEmail = user.Email;
            return View("EmailConfirmationResult");
        }

        ViewBag.ErrorMessage = "Có lỗi xảy ra khi xác nhận email. Liên kết có thể đã hết hạn.";
        ViewBag.UserId = userId;
        return View("EmailConfirmationResult");
    }

    /// <summary>
    /// Resend email confirmation
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendEmailConfirmation(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            TempData["ErrorMessage"] = "Vui lòng cung cấp địa chỉ email.";
            return RedirectToAction("EmailConfirmationSent");
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            // Don't reveal that the user does not exist
            TempData["SuccessMessage"] = "Nếu email tồn tại, email xác nhận đã được gửi lại.";
            return RedirectToAction("EmailConfirmationSent");
        }

        if (user.EmailConfirmed)
        {
            TempData["InfoMessage"] = "Email đã được xác nhận trước đó.";
            return RedirectToAction("Login");
        }

        try
        {
            var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = Url.Action(
                "ConfirmEmail",
                "Account",
                new { userId = user.Id, code = emailToken },
                protocol: Request.Scheme
            ) ?? throw new InvalidOperationException("Failed to generate confirmation URL");

            await _emailService.SendEmailConfirmationAsync(
                user.Email!,
                emailToken,
                callbackUrl
            );

            _logger.LogInformation("Email confirmation resent to {Email}", user.Email);
            TempData["SuccessMessage"] = $"Email xác nhận đã được gửi lại đến {email}.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to resend email confirmation to {Email}", email);
            TempData["ErrorMessage"] = "Có lỗi xảy ra khi gửi email. Vui lòng thử lại sau.";
        }

        TempData["UserEmail"] = email;
        return RedirectToAction("EmailConfirmationSent");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Action(
            nameof(ExternalLoginCallback),
            "Account",
            new { ReturnUrl = returnUrl }
        );

        var properties = _signInManager.ConfigureExternalAuthenticationProperties(
            provider,
            redirectUrl
        );

        _logger.LogInformation("Initiating external login with provider: {Provider}", provider);

        return Challenge(properties, provider);
    }

    /// <summary>
    /// Handle callback from external authentication provider
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        returnUrl ??= Url.Content("~/");

        if (remoteError != null)
        {
            _logger.LogWarning("External login error: {Error}", remoteError);
            TempData["ErrorMessage"] = $"Error from external provider: {remoteError}";
            return RedirectToAction(nameof(Login), new { ReturnUrl = returnUrl });
        }

        // Get information from the external login provider
        var externalLoginInfo = await _signInManager.GetExternalLoginInfoAsync();
        if (externalLoginInfo == null)
        {
            _logger.LogWarning("External login info is null");
            TempData["ErrorMessage"] = "Error loading external login information.";
            return RedirectToAction(nameof(Login), new { ReturnUrl = returnUrl });
        }

        try
        {
            // Extract user information from external provider
            var email = externalLoginInfo.Principal.FindFirstValue(ClaimTypes.Email)
                ?? throw new InvalidOperationException("Email not provided by external provider");

            var givenName = externalLoginInfo.Principal.FindFirstValue(ClaimTypes.GivenName) ?? string.Empty;
            var surname = externalLoginInfo.Principal.FindFirstValue(ClaimTypes.Surname) ?? string.Empty;

            // If no separate first/last names, try to split the full name
            if (string.IsNullOrEmpty(givenName) && string.IsNullOrEmpty(surname))
            {
                var name = externalLoginInfo.Principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
                if (!string.IsNullOrEmpty(name))
                {
                    var nameParts = name.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                    givenName = nameParts.Length > 0 ? nameParts[0] : string.Empty;
                    surname = nameParts.Length > 1 ? nameParts[1] : string.Empty;
                }
            }

            var picture = externalLoginInfo.Principal.FindFirstValue("picture")
                ?? externalLoginInfo.Principal.FindFirstValue("urn:google:picture");

            // Create DTO
            var externalLoginInfoDto = new ExternalLoginInfoDto
            {
                Provider = externalLoginInfo.LoginProvider,
                ProviderType = MapProviderNameToEnum(externalLoginInfo.LoginProvider),
                ProviderKey = externalLoginInfo.ProviderKey,
                Email = email,
                FirstName = givenName,
                LastName = surname,
                ProfilePictureUrl = picture
            };

            // Process external login using CQRS command
            var command = new ProcessExternalLoginCommand
            {
                ExternalLoginInfo = externalLoginInfoDto,
                DefaultUserRole = UserRole.Student, // Default to Student, can be customized
                ReturnUrl = returnUrl
            };

            var result = await _mediator.Send(command);

            if (result.Succeeded && result.UserId.HasValue)
            {
                // Sign in the user with this external login provider
                var user = await _userManager.FindByIdAsync(result.UserId.Value.ToString());
                if (user != null)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    _logger.LogInformation(
                        "User {Email} logged in with {Provider} provider",
                        result.Email,
                        externalLoginInfo.LoginProvider
                    );

                    // Redirect based on whether this is a new user
                    if (result.IsNewUser && result.RequiresProfileCompletion)
                    {
                        TempData["InfoMessage"] = "Welcome! Please complete your profile.";
                        // Redirect to profile completion page or directly to app
                    }

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "Home");
                }
            }

            // If we got here, something went wrong
            _logger.LogError("External login failed: {Error}", result.ErrorMessage);
            TempData["ErrorMessage"] = result.ErrorMessage ?? "External login failed";
            return RedirectToAction(nameof(Login), new { ReturnUrl = returnUrl });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception during external login callback");
            TempData["ErrorMessage"] = "An error occurred during external login";
            return RedirectToAction(nameof(Login), new { ReturnUrl = returnUrl });
        }
    }

    /// <summary>
    /// Maps provider name string to ExternalAuthProvider enum
    /// </summary>
    private static ExternalAuthProvider MapProviderNameToEnum(string providerName)
    {
        return providerName.ToLowerInvariant() switch
        {
            "google" => ExternalAuthProvider.Google,
            _ => ExternalAuthProvider.None
        };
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
