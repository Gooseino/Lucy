using API1.DTOs;

namespace API1.Services
{
    public interface ICategoryService : ICrudService<CategoryDTO, CreateCategoryDTO, UpdateCategoryDTO, PatchCategoryDTO>
    {
    }
}
