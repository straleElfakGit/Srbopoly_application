namespace AuthService.TokenService;

using AuthService.Model;

public interface ITokenService
{
    string GenerateToken(User user);
}
