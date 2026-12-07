using API1.DTOs;

namespace API1.Services
{
    public interface ITokenService
    {
        TokenDTO CreateToken(int userId, string username, string role);
    }
}
