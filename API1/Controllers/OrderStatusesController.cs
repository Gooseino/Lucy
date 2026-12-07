using API1.Auth;
using API1.DTOs;
using API1.Services;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace API1.Controllers
{
    [ApiVersionNeutral]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Policies.AdminOnly)]
    public class OrderStatusesController : ApiControllerBase
    {
        private readonly IOrderStatusService _service;

        public OrderStatusesController(IOrderStatusService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationQuery query) =>
            PagedOk(await _service.GetPageAsync(query.Page, query.PageSize));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderStatusDTO dto)
        {
            var result = await _service.CreateAsync(dto);
            if (!result.IsSuccess) return Failure(result);
            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateOrderStatusDTO dto) =>
            NoContentOr(await _service.UpdateAsync(id, dto));

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, PatchOrderStatusDTO dto) =>
            NoContentOr(await _service.PatchAsync(id, dto));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) =>
            NoContentOr(await _service.DeleteAsync(id));
    }
}
