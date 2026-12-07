using API1.DTOs;

namespace API1.Services
{
    public interface IOrderItemService : ICrudService<OrderItemDTO, CreateOrderItemDTO, UpdateOrderItemDTO, PatchOrderItemDTO>
    {
    }
}
