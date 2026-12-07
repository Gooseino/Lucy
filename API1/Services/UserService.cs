using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace API1.Services
{
    public class UserService : CrudService<User, UserDTO, CreateUserDTO, UpdateUserDTO, PatchUserDTO>, IUserService
    {
        private readonly IRepository<Role> _roles;
        private readonly IRepository<Cart> _carts;
        private readonly IRepository<Order> _orders;
        private readonly IRepository<Reservation> _reservations;
        private readonly IPasswordHasher<User> _hasher;

        public UserService(
            IRepository<User> repository,
            IRepository<Role> roles,
            IRepository<Cart> carts,
            IRepository<Order> orders,
            IRepository<Reservation> reservations,
            IPasswordHasher<User> hasher,
            IMapper mapper) : base(repository, mapper)
        {
            _roles = roles;
            _carts = carts;
            _orders = orders;
            _reservations = reservations;
            _hasher = hasher;
        }

        protected override string EntityName => "Пользователь";

        protected override int GetId(User entity) => entity.IdUser;

        protected override async Task<ServiceResult?> ValidateAsync(User entity)
        {
            if (!await _roles.ExistsAsync(r => r.IdRole == entity.RoleId))
                return ServiceResult.NotFound($"Роль с id {entity.RoleId} не найдена");
            if (await Repository.ExistsAsync(u => u.Username == entity.Username && u.IdUser != entity.IdUser))
                return ServiceResult.Conflict($"Логин «{entity.Username}» уже занят");
            if (await Repository.ExistsAsync(u => u.Email == entity.Email && u.IdUser != entity.IdUser))
                return ServiceResult.Conflict($"Email «{entity.Email}» уже занят");
            return null;
        }

        protected override void BeforeSave(User entity, object dto)
        {
            var password = dto switch
            {
                CreateUserDTO c => c.Password,
                UpdateUserDTO u => u.Password,
                PatchUserDTO p => p.Password,
                _ => null
            };
            if (password is not null) entity.Password = _hasher.HashPassword(entity, password);
        }

        protected override async Task<ServiceResult?> ValidateDeleteAsync(User entity)
        {
            var id = entity.IdUser;
            if (await _carts.ExistsAsync(c => c.UserId == id)
                || await _orders.ExistsAsync(o => o.UserId == id)
                || await _reservations.ExistsAsync(r => r.UserId == id))
                return ServiceResult.Conflict("Нельзя удалить пользователя: у него есть корзина, заказы или резервирования");
            return null;
        }

        public async Task<ServiceResult> SetActiveAsync(int id, bool isActive)
        {
            var user = await Repository.GetByIdAsync(id);
            if (user is null) return NotFoundResult(id);

            user.IsActive = isActive;
            await Repository.SaveChangesAsync();
            return ServiceResult.Success();
        }
    }
}
