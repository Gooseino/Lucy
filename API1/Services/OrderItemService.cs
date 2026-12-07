using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class OrderItemService : CrudService<OrderItem, OrderItemDTO, CreateOrderItemDTO, UpdateOrderItemDTO, PatchOrderItemDTO>, IOrderItemService
    {
        private readonly IRepository<Order> _orders;
        private readonly IRepository<Product> _products;

        public OrderItemService(
            IRepository<OrderItem> repository,
            IRepository<Order> orders,
            IRepository<Product> products,
            IMapper mapper) : base(repository, mapper)
        {
            _orders = orders;
            _products = products;
        }

        protected override string EntityName => "Позиция заказа";

        protected override int GetId(OrderItem entity) => entity.IdOrderItem;

        protected override async Task<ServiceResult?> ValidateAsync(OrderItem entity)
        {
            if (!await _orders.ExistsAsync(o => o.IdOrder == entity.OrderId))
                return ServiceResult.NotFound($"Заказ с id {entity.OrderId} не найден");
            if (!await _products.ExistsAsync(p => p.IdProduct == entity.ProductId))
                return ServiceResult.NotFound($"Товар с id {entity.ProductId} не найден");
            return null;
        }
    }
}
