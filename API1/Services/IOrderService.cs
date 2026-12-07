using API1.DTOs;

namespace API1.Services
{
    public interface IOrderService : ICrudService<OrderDTO, CreateOrderDTO, UpdateOrderDTO, PatchOrderDTO>
    {
    }
}
