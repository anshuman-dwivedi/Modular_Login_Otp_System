using Microsoft.Extensions.Caching.Distributed;
using Users.Application.Interfaces;
using Notifications.Application;
using Notifications.Application.Interfaces;

namespace Users.Application.Services;

public class AuthService : IAuthService
{
    private readonly ISmsService _smsService;
    private readonly IDistributedCache _cache;
    private readonly IJwtProvider _jwtProvider;

    public AuthService(ISmsService smsService,IDistributedCache cache,IJwtProvider jwtProvider)
    {
        _smsService = smsService;
        _cache = cache;
        _jwtProvider = jwtProvider;
    }

    public async Task SendOtpAsync(string phoneNumber)
    {
        var otp = new Random().Next(1000, 9999).ToString();

        await _cache.SetStringAsync(
            $"otp:{phoneNumber}",
            otp,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });

        await _smsService.SendOtpAsync(phoneNumber, otp);
    }

    public async Task<string> VerifyOtpAsync(string phoneNumber, string otp)
    {
        var storedOtp = await _cache.GetStringAsync($"otp:{phoneNumber}");

        if (storedOtp != otp)
            throw new Exception("Invalid OTP");

        return _jwtProvider.GenerateToken(phoneNumber);
    }
}
