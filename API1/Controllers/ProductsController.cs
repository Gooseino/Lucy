using API1.Auth;
using API1.DTOs;
using API1.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API1.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route("api/[controller]")]
    public class ProductsController : ApiControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetAll([FromQuery] PaginationQuery query) =>
            PagedOk(await _service.GetPageAsync(query.Page, query.PageSize));

        // v2: тот же сервис, но другой контракт — карточка товара и страница в теле ответа.
        // В Swagger обе реализации представлены одним GET с выбором api-version.
        [HttpGet]
        [MapToApiVersion("2.0")]
        public async Task<IActionResult> GetAllV2([FromQuery] PaginationQuery query)
        {
            var page = await _service.GetPageAsync(query.Page, query.PageSize);
            Response.Headers["X-Total-Count"] = page.TotalCount.ToString();
            return Ok(ProductCatalogV2.From(page, query.Page, query.PageSize));
        }

        [HttpGet("{id}")]
        [MapToApiVersion("1.0")]
        [MapToApiVersion("2.0")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        [MapToApiVersion("1.0")]
        [MapToApiVersion("2.0")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Create(CreateProductDTO dto)
        {
            var result = await _service.CreateAsync(dto);
            if (!result.IsSuccess) return Failure(result);
            var version = HttpContext.GetRequestedApiVersion();
            return Created($"/api/Products/{result.Value!.Id}?api-version={version}", result.Value);
        }

        [HttpPut("{id}")]
        [MapToApiVersion("1.0")]
        [MapToApiVersion("2.0")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Update(int id, UpdateProductDTO dto) =>
            NoContentOr(await _service.UpdateAsync(id, dto));

        [HttpPatch("{id}")]
        [MapToApiVersion("1.0")]
        [MapToApiVersion("2.0")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Patch(int id, PatchProductDTO dto) =>
            NoContentOr(await _service.PatchAsync(id, dto));

        [HttpDelete("{id}")]
        [MapToApiVersion("1.0")]
        [MapToApiVersion("2.0")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Delete(int id) =>
            NoContentOr(await _service.DeleteAsync(id));
    }
}
