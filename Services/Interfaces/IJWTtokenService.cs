namespace JwtAuthentication.Services.Interfaces
{
    public interface IJWTtokenService
    {

       string GenerateToken(string username);
    }
}
