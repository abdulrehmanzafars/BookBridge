using BookBridge.Models.Entities;

namespace BookBridge.Services.Interfaces;

// Keeps registration verification codes separate from password reset codes.
public enum OtpPurpose
{
    EmailVerification,
    PasswordReset
}

public enum OtpResult
{
    Success,
    Invalid,
    Expired,
    TooManyAttempts
}

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string htmlBody);
}

public interface IOtpService
{
    Task<bool> SendOtpAsync(ApplicationUser user, OtpPurpose purpose = OtpPurpose.EmailVerification);
    Task<OtpResult> VerifyOtpAsync(ApplicationUser user, string code, OtpPurpose purpose = OtpPurpose.EmailVerification);
    int GetResendSecondsRemaining(string userId, OtpPurpose purpose = OtpPurpose.EmailVerification);
}
