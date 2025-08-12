namespace Infinity_Bank.Models.Authentication
{
    public interface ITokenService
    {
       
        string GenerateJwtToken(User user);
        string GenerateRefreshToken(User user);
    }

}
