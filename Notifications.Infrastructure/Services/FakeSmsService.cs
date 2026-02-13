using Microsoft.Extensions.Logging;
using Notifications.Application.Interfaces;

namespace Notifications.Infrastructure.Services;

public class FakeSmsService : ISmsService
{
    private readonly ILogger<FakeSmsService> _logger;

    public FakeSmsService(ILogger<FakeSmsService> logger)
    {
        _logger = logger;
    }

    public Task SendOtpAsync(string phoneNumber, string otp)
    {
        _logger.LogInformation(
            "OTP for {Phone} is {Otp}",
            phoneNumber,
            otp);

        Console.WriteLine($" OTP for {phoneNumber}: {otp}");

        return Task.CompletedTask;
    }
}
