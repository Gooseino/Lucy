using API1.DTOs;

namespace API1.Services
{
    public interface IRoleService : ICrudService<RoleDTO, CreateRoleDTO, UpdateRoleDTO, PatchRoleDTO>
    {
    }
}
