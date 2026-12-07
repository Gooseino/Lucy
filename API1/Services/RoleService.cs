using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class RoleService : CrudService<Role, RoleDTO, CreateRoleDTO, UpdateRoleDTO, PatchRoleDTO>, IRoleService
    {
        private readonly IRepository<User> _users;

        public RoleService(IRepository<Role> repository, IRepository<User> users, IMapper mapper) : base(repository, mapper)
        {
            _users = users;
        }

        protected override string EntityName => "Роль";

        protected override int GetId(Role entity) => entity.IdRole;

        protected override async Task<ServiceResult?> ValidateAsync(Role entity)
        {
            if (await Repository.ExistsAsync(r => r.RoleName == entity.RoleName && r.IdRole != entity.IdRole))
                return ServiceResult.Conflict($"Роль «{entity.RoleName}» уже существует");
            return null;
        }

        protected override async Task<ServiceResult?> ValidateDeleteAsync(Role entity)
        {
            if (await _users.ExistsAsync(u => u.RoleId == entity.IdRole))
                return ServiceResult.Conflict("Нельзя удалить роль: у неё есть пользователи");
            return null;
        }
    }
}
