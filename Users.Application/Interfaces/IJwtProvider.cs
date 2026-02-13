namespace Users.Application.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(string phoneNumber);
}