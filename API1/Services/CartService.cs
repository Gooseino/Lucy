using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;
using Microsoft.Data.SqlClient;
using System.Transactions;

namespace API1.Services
{
    public class CartService : CrudService<Cart, CartDTO, CreateCartDTO, UpdateCartDTO, PatchCartDTO>, ICartService
    {
        private readonly IRepository<Product> _products;
        private readonly IRepository<User> _users;
        private readonly IRepository<CartItem> _cartItems;

        public CartService(
            IRepository<Cart> repository,
            IRepository<Product> products,
            IRepository<User> users,
            IRepository<CartItem> cartItems,
            IMapper mapper) : base(repository, mapper)
        {
            _products = products;
            _users = users;
            _cartItems = cartItems;
        }

        public async Task<List<CartItemDTO>> GetMineAsync(int userId)
        {
            var cart = await Repository.FirstOrDefaultAsync(c => c.UserId == userId);
            return cart is null ? [] : Mapper.Map<List<CartItemDTO>>(cart.CartItems.OrderBy(i => i.IdCartItem));
        }

        public async Task<ServiceResult> SetQuantityAsync(int userId, int productId, int quantity)
        {
            try
            {
                using var transaction = new TransactionScope(TransactionScopeOption.Required,
                    new TransactionOptions { IsolationLevel = IsolationLevel.Serializable },
                    TransactionScopeAsyncFlowOption.Enabled);
                var cart = await Repository.FirstOrDefaultAsync(c => c.UserId == userId);
                var lines = cart?.CartItems.Where(i => i.ProductId == productId)
                    .OrderBy(i => i.IdCartItem).ToList() ?? [];

                if (quantity == 0)
                {
                    _cartItems.RemoveRange(lines);
                }
                else
                {
                    var product = await _products.GetByIdAsync(productId);
                    if (product is null) return ServiceResult.NotFound("Товар не найден");
                    if (quantity > product.StockQuantity)
                        return ServiceResult.Conflict($"Доступно единиц товара: {product.StockQuantity}");

                    if (cart is null)
                    {
                        cart = new Cart { UserId = userId, CreatedDate = DateOnly.FromDateTime(DateTime.UtcNow) };
                        Repository.Add(cart);
                    }
                    if (lines.Count == 0)
                        cart.CartItems.Add(new CartItem { ProductId = productId, Quantity = quantity });
                    else
                    {
                        lines[0].Quantity = quantity;
                        _cartItems.RemoveRange(lines.Skip(1));
                    }
                }
                await Repository.SaveChangesAsync();
                transaction.Complete();
                return ServiceResult.Success();
            }
            catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 })
            {
                return ServiceResult.Conflict("Корзина изменилась одновременно в другом запросе. Обновите её и повторите.");
            }
        }
        protected override string EntityName => "Корзина";

        protected override int GetId(Cart entity) => entity.IdCart;

        protected override async Task<ServiceResult?> ValidateAsync(Cart entity)
        {
            if (!await _users.ExistsAsync(u => u.IdUser == entity.UserId))
                return ServiceResult.NotFound($"Пользователь с id {entity.UserId} не найден");
            if (await Repository.ExistsAsync(c => c.UserId == entity.UserId && c.IdCart != entity.IdCart))
                return ServiceResult.Conflict($"У пользователя с id {entity.UserId} уже есть корзина");
            return null;
        }

        protected override void BeforeDelete(Cart entity) => _cartItems.RemoveRange(entity.CartItems);
    }
}

