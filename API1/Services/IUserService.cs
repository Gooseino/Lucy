using API1.DTOs;

namespace API1.Services
{
    public interface IUserService : ICrudService<UserDTO, CreateUserDTO, UpdateUserDTO, PatchUserDTO>
    {
        Task<ServiceResult> SetActiveAsync(int id, bool isActive);
    }
}
