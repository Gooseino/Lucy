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
    [Authorize]
    public class ReservationsController : ApiControllerBase
    {
        private readonly IReservationService _service;
        private readonly IAuthorizationService _authorization;

        public ReservationsController(IReservationService service, IAuthorizationService authorization)
        {
            _service = service;
            _authorization = authorization;
        }

        [HttpGet]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationQuery query) =>
            PagedOk(await _service.GetPageAsync(query.Page, query.PageSize));

        [HttpGet("my")]
        public async Task<IActionResult> GetMy([FromQuery] PaginationQuery query) =>
            PagedOk(await _service.GetPageByUserAsync(User.GetUserId()!.Value, query.Page, query.PageSize));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto is null) return NotFound();

            var access = await _authorization.AuthorizeAsync(User, dto, Policies.OwnerOrAdmin);
            return access.Succeeded ? Ok(dto) : Forbidden(access);
        }

        [HttpPost]
        public async Task<IActionResult> Reserve(CreateReservationDTO dto)
        {
            var access = await _authorization.AuthorizeAsync(User, dto, Policies.OwnerOrAdmin);
            if (!access.Succeeded) return Forbidden(access);

            var result = await _service.ReserveAsync(dto);
            if (!result.IsSuccess) return Failure(result);
            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await _service.GetByIdAsync(id);
            if (reservation is null) return NotFound();

            var access = await _authorization.AuthorizeAsync(User, reservation, Policies.OwnerOrAdmin);
            if (!access.Succeeded) return Forbidden(access);

            var result = await _service.CancelAsync(id);
            return result.IsSuccess ? Ok(result.Value) : Failure(result);
        }
    }
}
