using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using OrderFlow.SharedKernel.Interfaces;

namespace Users.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? PhoneNumber =>
        _httpContextAccessor
            .HttpContext?
            .User?
            .FindFirst(ClaimTypes.Name)?
            .Value;
}

