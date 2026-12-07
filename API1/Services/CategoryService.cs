using API1.DTOs;
using API1.Models;
using API1.Repositories;
using AutoMapper;

namespace API1.Services
{
    public class CategoryService : CrudService<Category, CategoryDTO, CreateCategoryDTO, UpdateCategoryDTO, PatchCategoryDTO>, ICategoryService
    {
        private readonly IRepository<Product> _products;

        public CategoryService(IRepository<Category> repository, IRepository<Product> products, IMapper mapper) : base(repository, mapper)
        {
            _products = products;
        }

        protected override string EntityName => "Категория";

        protected override int GetId(Category entity) => entity.IdCategory;

        protected override async Task<ServiceResult?> ValidateAsync(Category entity)
        {
            if (await Repository.ExistsAsync(c => c.CategoryName == entity.CategoryName && c.IdCategory != entity.IdCategory))
                return ServiceResult.Conflict($"Категория «{entity.CategoryName}» уже существует");
            return null;
        }

        protected override async Task<ServiceResult?> ValidateDeleteAsync(Category entity)
        {
            if (await _products.ExistsAsync(p => p.CategoryId == entity.IdCategory))
                return ServiceResult.Conflict("Нельзя удалить категорию: в ней есть товары");
            return null;
        }
    }
}
