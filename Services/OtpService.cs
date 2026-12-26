using System.Net;
using System.Security.Cryptography;
using System.Text;
using BookBridge.Models.Entities;
using BookBridge.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BookBridge.Services;

public class OtpService : IOtpService
{
    private const int MaxAttempts = 5;
    private static readonly TimeSpan OtpLifetime = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);

    private readonly IMemoryCache _cache;
    private readonly IEmailService _emailService;
    private readonly ILogger<OtpService> _logger;

    public OtpService(IMemoryCache cache, IEmailService emailService, ILogger<OtpService> logger)
    {
        _cache = cache;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<bool> SendOtpAsync(ApplicationUser user, OtpPurpose purpose = OtpPurpose.EmailVerification)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidOperationException("User does not have an email address.");

        if (GetResendSecondsRemaining(user.Id, purpose) > 0)
            return false;

        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var (subject, htmlBody) = BuildEmailContent(user.FullName, code, purpose);

        try
        {
            await _emailService.SendAsync(user.Email, subject, htmlBody);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not dispatch {Purpose} OTP email for user {UserId}.", purpose, user.Id);
            throw;
        }

        var now = DateTime.UtcNow;
        var entry = new OtpCacheEntry
        {
            CodeHash = ComputeHash(user.Id, code, purpose),
            ExpiresAtUtc = now.Add(OtpLifetime),
            LastSentAtUtc = now,
            Attempts = 0,
            Invalidated = false
        };

        _cache.Set(CacheKey(user.Id, purpose), entry, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = OtpLifetime
        });

        return true;
    }

    public Task<OtpResult> VerifyOtpAsync(ApplicationUser user, string code, OtpPurpose purpose = OtpPurpose.EmailVerification)
    {
        var key = CacheKey(user.Id, purpose);
        if (!_cache.TryGetValue(key, out OtpCacheEntry? entry) || entry == null)
            return Task.FromResult(OtpResult.Expired);

        lock (entry.SyncRoot)
        {
            if (DateTime.UtcNow > entry.ExpiresAtUtc)
            {
                _cache.Remove(key);
                return Task.FromResult(OtpResult.Expired);
            }

            if (entry.Invalidated || entry.Attempts >= MaxAttempts)
                return Task.FromResult(OtpResult.TooManyAttempts);

            var normalizedCode = (code ?? string.Empty).Trim();
            var candidateHash = ComputeHash(user.Id, normalizedCode, purpose);

            if (entry.CodeHash.Length == candidateHash.Length &&
                CryptographicOperations.FixedTimeEquals(entry.CodeHash, candidateHash))
            {
                // Single-use: remove immediately once verified.
                _cache.Remove(key);
                return Task.FromResult(OtpResult.Success);
            }

            entry.Attempts++;
            if (entry.Attempts >= MaxAttempts)
            {
                entry.Invalidated = true;
                entry.CodeHash = Array.Empty<byte>();
                return Task.FromResult(OtpResult.TooManyAttempts);
            }

            return Task.FromResult(OtpResult.Invalid);
        }
    }

    public int GetResendSecondsRemaining(string userId, OtpPurpose purpose = OtpPurpose.EmailVerification)
    {
        if (!_cache.TryGetValue(CacheKey(userId, purpose), out OtpCacheEntry? entry) || entry == null)
            return 0;

        var elapsed = DateTime.UtcNow - entry.LastSentAtUtc;
        var remaining = ResendCooldown - elapsed;
        return remaining > TimeSpan.Zero ? (int)Math.Ceiling(remaining.TotalSeconds) : 0;
    }

    // Separate cache key prefix per purpose so registration and reset OTPs never collide.
    private static string CacheKey(string userId, OtpPurpose purpose) =>
        purpose == OtpPurpose.PasswordReset
            ? $"password-reset-otp:{userId}"
            : $"email-otp:{userId}";

    // Include purpose and userId in the hash so a code cannot be reused across users or purposes.
    private static byte[] ComputeHash(string userId, string code, OtpPurpose purpose)
    {
        var bytes = Encoding.UTF8.GetBytes($"{purpose}:{userId}:{code}");
        return SHA256.HashData(bytes);
    }

    private static (string Subject, string HtmlBody) BuildEmailContent(string fullName, string code, OtpPurpose purpose)
    {
        var safeName = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? "Reader" : fullName);

        if (purpose == OtpPurpose.PasswordReset)
        {
            var resetBody = $"""
                <div style="font-family: Arial, sans-serif; max-width: 520px; margin: 0 auto; padding: 24px; color: #1f2937; border: 1px solid #e5e7eb; border-radius: 12px;">
                    <h2 style="margin: 0 0 12px; color: #4f46e5;">BookBridge</h2>
                    <p style="margin: 0 0 16px;">Hi {safeName},</p>
                    <p style="margin: 0 0 16px; font-size: 16px;">Your password reset code is <strong>{code}</strong></p>
                    <p style="margin: 0 0 16px; font-size: 14px; color: #4b5563;">This code expires in 10 minutes.</p>
                    <p style="margin: 0; font-size: 13px; color: #6b7280;">If you did not request a password reset, you can safely ignore this email.</p>
                </div>
                """;
            return ("Reset your BookBridge password", resetBody);
        }

        var verifyBody = $"""
            <div style="font-family: Arial, sans-serif; max-width: 520px; margin: 0 auto; padding: 24px; color: #1f2937; border: 1px solid #e5e7eb; border-radius: 12px;">
                <h2 style="margin: 0 0 12px; color: #4f46e5;">BookBridge</h2>
                <p style="margin: 0 0 16px;">Hi {safeName},</p>
                <p style="margin: 0 0 16px; font-size: 16px;">Your verification code is <strong>{code}</strong></p>
                <p style="margin: 0 0 16px; font-size: 14px; color: #4b5563;">This code expires in 10 minutes.</p>
                <p style="margin: 0; font-size: 13px; color: #6b7280;">If you did not sign up for BookBridge, you can safely ignore this email.</p>
            </div>
            """;
        return ("Verify your BookBridge email", verifyBody);
    }

    private sealed class OtpCacheEntry
    {
        public object SyncRoot { get; } = new();
        public byte[] CodeHash { get; set; } = Array.Empty<byte>();
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime LastSentAtUtc { get; set; }
        public int Attempts { get; set; }
        public bool Invalidated { get; set; }
    }
}
