using API1.DTOs;

namespace API1.Services
{
    public interface IOrderStatusService : ICrudService<OrderStatusDTO, CreateOrderStatusDTO, UpdateOrderStatusDTO, PatchOrderStatusDTO>
    {
    }
}
