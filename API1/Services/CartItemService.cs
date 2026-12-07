using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class CartItemService : CrudService<CartItem, CartItemDTO, CreateCartItemDTO, UpdateCartItemDTO, PatchCartItemDTO>, ICartItemService
    {
        private readonly IRepository<Cart> _carts;
        private readonly IRepository<Product> _products;

        public CartItemService(
            IRepository<CartItem> repository,
            IRepository<Cart> carts,
            IRepository<Product> products,
            IMapper mapper) : base(repository, mapper)
        {
            _carts = carts;
            _products = products;
        }

        protected override string EntityName => "Позиция корзины";

        protected override int GetId(CartItem entity) => entity.IdCartItem;

        protected override async Task<ServiceResult?> ValidateAsync(CartItem entity)
        {
            if (!await _carts.ExistsAsync(c => c.IdCart == entity.CartId))
                return ServiceResult.NotFound($"Корзина с id {entity.CartId} не найдена");
            if (!await _products.ExistsAsync(p => p.IdProduct == entity.ProductId))
                return ServiceResult.NotFound($"Товар с id {entity.ProductId} не найден");
            return null;
        }
    }
}
