using API1.DTOs;

namespace API1.Services
{
    public interface ICartService : ICrudService<CartDTO, CreateCartDTO, UpdateCartDTO, PatchCartDTO>
    {
        Task<List<CartItemDTO>> GetMineAsync(int userId);
        Task<ServiceResult> SetQuantityAsync(int userId, int productId, int quantity);
    }
}

