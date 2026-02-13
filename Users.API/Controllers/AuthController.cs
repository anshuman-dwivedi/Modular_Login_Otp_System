using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Users.Application.Interfaces;
using OrderFlow.SharedKernel.Interfaces;
namespace Users.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("send-otp")]
    public async Task<IActionResult> SendOtp([FromBody] string phoneNumber)
    {
        await _authService.SendOtpAsync(phoneNumber);
        return Ok("OTP sent successfully");
        throw new Exception("Test exception");
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(
        [FromQuery] string phoneNumber,
        [FromQuery] string otp)
    {
        var token = await _authService.VerifyOtpAsync(phoneNumber, otp);
        return Ok(token);
    }
    [Authorize]
    [HttpGet("me")]
    public IActionResult GetCurrentUser(
    [FromServices] ICurrentUserService currentUser)
    {
        return Ok(new
        {
            Phone = currentUser.PhoneNumber
        });
    }

}
