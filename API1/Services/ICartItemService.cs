using API1.DTOs;

namespace API1.Services
{
    public interface ICartItemService : ICrudService<CartItemDTO, CreateCartItemDTO, UpdateCartItemDTO, PatchCartItemDTO>
    {
    }
}
