using API1.Auth;
using API1.DTOs;
using API1.Models;
using API1.Repositories;
using Microsoft.AspNetCore.Identity;

namespace API1.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly IRepository<User> _users;
        private readonly IRepository<Role> _roles;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ITokenService _tokens;

        public AuthService(
            IUserService userService,
            IRepository<User> users,
            IRepository<Role> roles,
            IPasswordHasher<User> hasher,
            ITokenService tokens)
        {
            _userService = userService;
            _users = users;
            _roles = roles;
            _hasher = hasher;
            _tokens = tokens;
        }

        public async Task<ServiceResult<TokenDTO>> RegisterAsync(RegisterDTO dto)
        {
            var role = await _roles.FirstOrDefaultAsync(r => r.RoleName == AppRoles.Customer);
            if (role is null)
                return ServiceResult<TokenDTO>.From(ServiceResult.NotFound($"Роль «{AppRoles.Customer}» не найдена"));

            var created = await _userService.CreateAsync(new CreateUserDTO
            {
                RoleId = role.IdRole,
                Username = dto.Username,
                Password = dto.Password,
                Email = dto.Email,
                Phone = dto.Phone
            });
            if (!created.IsSuccess) return ServiceResult<TokenDTO>.From(created);
            var user = created.Value!;
            return ServiceResult<TokenDTO>.Success(_tokens.CreateToken(user.Id, user.Username, role.RoleName));
        }

        public async Task<ServiceResult<TokenDTO>> LoginAsync(LoginDTO dto)
        {
            var user = await _users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user is null || !await VerifyPasswordAsync(user, dto.Password))
                return ServiceResult<TokenDTO>.From(ServiceResult.Unauthorized("Неверный логин или пароль"));

            if (!user.IsActive)
                return ServiceResult<TokenDTO>.From(ServiceResult.Forbidden("Учётная запись заблокирована"));

            return ServiceResult<TokenDTO>.Success(_tokens.CreateToken(user.IdUser, user.Username, user.Role.RoleName));
        }

        private async Task<bool> VerifyPasswordAsync(User user, string password)
        {
            PasswordVerificationResult result;
            try
            {
                result = _hasher.VerifyHashedPassword(user, user.Password, password);
            }
            catch (FormatException)
            {
                return false;
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.Password = _hasher.HashPassword(user, password);
                await _users.SaveChangesAsync();
            }

            return result != PasswordVerificationResult.Failed;
        }
    }
}
