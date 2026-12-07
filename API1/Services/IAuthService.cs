using API1.DTOs;

namespace API1.Services
{
    public interface IAuthService
    {
        Task<ServiceResult<TokenDTO>> RegisterAsync(RegisterDTO dto);

        Task<ServiceResult<TokenDTO>> LoginAsync(LoginDTO dto);
    }
}
