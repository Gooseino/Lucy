using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class OrderStatusService : CrudService<OrderStatus, OrderStatusDTO, CreateOrderStatusDTO, UpdateOrderStatusDTO, PatchOrderStatusDTO>, IOrderStatusService
    {
        private readonly IRepository<Order> _orders;

        public OrderStatusService(IRepository<OrderStatus> repository, IRepository<Order> orders, IMapper mapper) : base(repository, mapper)
        {
            _orders = orders;
        }

        protected override string EntityName => "Статус заказа";

        protected override int GetId(OrderStatus entity) => entity.IdStatus;

        protected override async Task<ServiceResult?> ValidateAsync(OrderStatus entity)
        {
            if (await Repository.ExistsAsync(s => s.StatusName == entity.StatusName && s.IdStatus != entity.IdStatus))
                return ServiceResult.Conflict($"Статус «{entity.StatusName}» уже существует");
            return null;
        }

        protected override async Task<ServiceResult?> ValidateDeleteAsync(OrderStatus entity)
        {
            if (await _orders.ExistsAsync(o => o.StatusId == entity.IdStatus))
                return ServiceResult.Conflict("Нельзя удалить статус: он используется в заказах");
            return null;
        }
    }
}
