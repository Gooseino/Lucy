using API1.DTOs;

namespace API1.Services
{
    public interface IProductService : ICrudService<ProductDTO, CreateProductDTO, UpdateProductDTO, PatchProductDTO>
    {
    }
}
