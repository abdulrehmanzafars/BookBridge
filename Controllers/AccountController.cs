using BookBridge.Models.Entities;
using BookBridge.Models.ViewModels;
using BookBridge.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookBridge.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IOtpService _otpService;

    public AccountController(UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        IOtpService otpService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _otpService = otpService;
    }

    [HttpGet]
    public IActionResult Register() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Dashboard") : View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (!model.AgreeToTerms) { ModelState.AddModelError("", "You must agree to the terms."); return View(model); }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            PhoneNumber = model.PhoneNumber,
            City = model.City
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole("User"));
            await _userManager.AddToRoleAsync(user, "User");

            try
            {
                await _otpService.SendOtpAsync(user);
                TempData["Info"] = "We sent a 6-digit verification code to your email.";
            }
            catch
            {
                TempData["Error"] = "Could not send the code, please try Resend.";
            }
            return RedirectToAction(nameof(VerifyOtp), new { email = user.Email });
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);
        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null) { ModelState.AddModelError("", "Invalid email or password."); return View(model); }

        if (!user.EmailConfirmed &&
            !await _userManager.IsLockedOutAsync(user) &&
            await _userManager.CheckPasswordAsync(user, model.Password))
        {
            try
            {
                var sent = await _otpService.SendOtpAsync(user);
                TempData["Info"] = sent
                    ? "Please verify your email. We sent a 6-digit code to your inbox."
                    : "Please verify your email using the code already sent to your inbox.";
            }
            catch
            {
                TempData["Error"] = "Could not send the code, please try Resend.";
            }
            return RedirectToAction(nameof(VerifyOtp), new { email = user.Email });
        }

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            user.LastActive = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Dashboard");
        }

        if (result.IsLockedOut)
            ModelState.AddModelError("", "Account locked. Try again in 5 minutes.");
        else
            ModelState.AddModelError("", "Invalid email or password.");

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private const string ForgotPasswordGenericMessage =
        "If an eligible account exists for that email, a 6-digit password reset code has been sent.";

    // Step 1: Enter email and send a PasswordReset OTP (same message whether or not email exists).
    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim();
        var user = await _userManager.FindByEmailAsync(email);

        // Do not send reset codes for missing accounts or Admin accounts.
        if (user != null && !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            try
            {
                await _otpService.SendOtpAsync(user, OtpPurpose.PasswordReset);
            }
            catch
            {
                // Keep the response identical so we do not reveal whether the email exists.
            }
        }

        TempData["Info"] = ForgotPasswordGenericMessage;
        return RedirectToAction(nameof(ResetPassword), new { email });
    }

    // Step 2: Enter the 6-digit OTP and new password.
    [HttpGet]
    public async Task<IActionResult> ResetPassword(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return RedirectToAction(nameof(ForgotPassword));

        var trimmedEmail = email.Trim();
        var user = await _userManager.FindByEmailAsync(trimmedEmail);
        var isEligible = user != null && !await _userManager.IsInRoleAsync(user, "Admin");

        ViewData["MaskedEmail"] = MaskEmail(trimmedEmail);
        return View(new ResetPasswordViewModel
        {
            Email = trimmedEmail,
            ResendSecondsRemaining = isEligible
                ? _otpService.GetResendSecondsRemaining(user!.Id, OtpPurpose.PasswordReset)
                : 0
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Email))
            return RedirectToAction(nameof(ForgotPassword));

        var trimmedEmail = model.Email.Trim();
        model.Email = trimmedEmail;
        ViewData["MaskedEmail"] = MaskEmail(trimmedEmail);

        var user = await _userManager.FindByEmailAsync(trimmedEmail);
        var isEligible = user != null && !await _userManager.IsInRoleAsync(user, "Admin");
        model.ResendSecondsRemaining = isEligible
            ? _otpService.GetResendSecondsRemaining(user!.Id, OtpPurpose.PasswordReset)
            : 0;

        if (!ModelState.IsValid)
            return View(model);

        // Same error for missing accounts and Admin accounts so neither is revealed or reset.
        if (!isEligible)
        {
            ModelState.AddModelError("", "Invalid or expired code.");
            return View(model);
        }

        // Check Identity password rules BEFORE consuming the OTP so a weak password does not waste the code.
        foreach (var validator in _userManager.PasswordValidators)
        {
            var passwordCheck = await validator.ValidateAsync(_userManager, user!, model.NewPassword);
            if (!passwordCheck.Succeeded)
            {
                foreach (var error in passwordCheck.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }
        }

        // Verify the PasswordReset OTP (separate from registration OTP and single-use).
        var otpResult = await _otpService.VerifyOtpAsync(user!, model.Code, OtpPurpose.PasswordReset);
        switch (otpResult)
        {
            case OtpResult.Success:
                var token = await _userManager.GeneratePasswordResetTokenAsync(user!);
                var result = await _userManager.ResetPasswordAsync(user!, token, model.NewPassword);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Your password has been reset successfully. You can now log in.";
                    return RedirectToAction(nameof(Login));
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                break;

            case OtpResult.Invalid:
                ModelState.AddModelError("", "Incorrect code.");
                break;

            case OtpResult.Expired:
                ModelState.AddModelError("", "This code has expired. Please request a new one.");
                break;

            case OtpResult.TooManyAttempts:
                ModelState.AddModelError("", "Too many wrong attempts. Please request a new code.");
                break;
        }

        model.ResendSecondsRemaining = _otpService.GetResendSecondsRemaining(user!.Id, OtpPurpose.PasswordReset);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendPasswordResetOtp(string email)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            var user = await _userManager.FindByEmailAsync(email.Trim());
            if (user != null && !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                try
                {
                    await _otpService.SendOtpAsync(user, OtpPurpose.PasswordReset);
                }
                catch
                {
                    // Keep the message generic so email existence is not leaked.
                }
            }
        }

        TempData["Info"] = ForgotPasswordGenericMessage;
        return RedirectToAction(nameof(ResetPassword), new { email = email?.Trim() });
    }

    [HttpGet]
    public async Task<IActionResult> VerifyOtp(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return RedirectToAction(nameof(Login));

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || user.EmailConfirmed)
            return RedirectToAction(nameof(Login));

        ViewData["MaskedEmail"] = MaskEmail(user.Email!);
        return View(new VerifyOtpViewModel
        {
            Email = user.Email!,
            ResendSecondsRemaining = _otpService.GetResendSecondsRemaining(user.Id)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Email))
            return RedirectToAction(nameof(Login));

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || user.EmailConfirmed)
            return RedirectToAction(nameof(Login));

        ViewData["MaskedEmail"] = MaskEmail(user.Email!);
        model.ResendSecondsRemaining = _otpService.GetResendSecondsRemaining(user.Id);

        if (!ModelState.IsValid)
            return View(model);

        var otpResult = await _otpService.VerifyOtpAsync(user, model.Code);
        switch (otpResult)
        {
            case OtpResult.Success:
                user.EmailConfirmed = true;
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(model);
                }

                if (!await _userManager.IsInRoleAsync(user, "User"))
                {
                    if (!await _roleManager.RoleExistsAsync("User"))
                        await _roleManager.CreateAsync(new IdentityRole("User"));
                    await _userManager.AddToRoleAsync(user, "User");
                }

                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["Success"] = $"Welcome to BookBridge, {user.FullName}!";
                return RedirectToAction("Index", "Dashboard");

            case OtpResult.Invalid:
                ModelState.AddModelError("", "Incorrect code.");
                break;

            case OtpResult.Expired:
                ModelState.AddModelError("", "This code has expired. Please request a new one.");
                break;

            case OtpResult.TooManyAttempts:
                ModelState.AddModelError("", "Too many wrong attempts. Please request a new code.");
                break;
        }

        model.ResendSecondsRemaining = _otpService.GetResendSecondsRemaining(user.Id);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendOtp(string email)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null && !user.EmailConfirmed)
            {
                try
                {
                    await _otpService.SendOtpAsync(user);
                }
                catch
                {
                    TempData["Error"] = "Could not send the code, please try Resend.";
                    return RedirectToAction(nameof(VerifyOtp), new { email });
                }
            }
        }

        TempData["Info"] = "If an unverified account exists and is eligible for a resend, a new verification code has been sent.";
        return RedirectToAction(nameof(VerifyOtp), new { email });
    }

    private static string MaskEmail(string email)
    {
        var atIndex = email.IndexOf('@');
        if (atIndex <= 0) return "***";
        var local = email[..atIndex];
        var domain = email[atIndex..];
        var visible = local.Length <= 2 ? local[..1] : local[..2];
        return $"{visible}****{domain}";
    }

    public IActionResult AccessDenied() => View();
}
