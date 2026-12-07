using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class OrderService : CrudService<Order, OrderDTO, CreateOrderDTO, UpdateOrderDTO, PatchOrderDTO>, IOrderService
    {
        private readonly IRepository<User> _users;
        private readonly IRepository<OrderStatus> _statuses;
        private readonly IRepository<OrderItem> _orderItems;

        public OrderService(
            IRepository<Order> repository,
            IRepository<User> users,
            IRepository<OrderStatus> statuses,
            IRepository<OrderItem> orderItems,
            IMapper mapper) : base(repository, mapper)
        {
            _users = users;
            _statuses = statuses;
            _orderItems = orderItems;
        }

        protected override string EntityName => "Заказ";

        protected override int GetId(Order entity) => entity.IdOrder;

        protected override async Task<ServiceResult?> ValidateAsync(Order entity)
        {
            if (!await _users.ExistsAsync(u => u.IdUser == entity.UserId))
                return ServiceResult.NotFound($"Пользователь с id {entity.UserId} не найден");
            if (!await _statuses.ExistsAsync(s => s.IdStatus == entity.StatusId))
                return ServiceResult.NotFound($"Статус заказа с id {entity.StatusId} не найден");
            return null;
        }

        protected override void BeforeDelete(Order entity) => _orderItems.RemoveRange(entity.OrderItems);
    }
}
