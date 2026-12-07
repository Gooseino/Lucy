using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class ProductService : CrudService<Product, ProductDTO, CreateProductDTO, UpdateProductDTO, PatchProductDTO>, IProductService
    {
        private readonly IRepository<Category> _categories;
        private readonly IRepository<CartItem> _cartItems;
        private readonly IRepository<OrderItem> _orderItems;
        private readonly IRepository<Reservation> _reservations;

        public ProductService(
            IRepository<Product> repository,
            IRepository<Category> categories,
            IRepository<CartItem> cartItems,
            IRepository<OrderItem> orderItems,
            IRepository<Reservation> reservations,
            IMapper mapper) : base(repository, mapper)
        {
            _categories = categories;
            _cartItems = cartItems;
            _orderItems = orderItems;
            _reservations = reservations;
        }

        protected override string EntityName => "Товар";

        protected override int GetId(Product entity) => entity.IdProduct;

        protected override async Task<ServiceResult?> ValidateAsync(Product entity)
        {
            if (!await _categories.ExistsAsync(c => c.IdCategory == entity.CategoryId))
                return ServiceResult.NotFound($"Категория с id {entity.CategoryId} не найдена");
            return null;
        }

        protected override async Task<ServiceResult?> ValidateDeleteAsync(Product entity)
        {
            var id = entity.IdProduct;
            if (await _cartItems.ExistsAsync(i => i.ProductId == id)
                || await _orderItems.ExistsAsync(i => i.ProductId == id)
                || await _reservations.ExistsAsync(r => r.ProductId == id))
                return ServiceResult.Conflict("Нельзя удалить товар: он есть в корзинах, заказах или резервированиях");
            return null;
        }
    }
}
