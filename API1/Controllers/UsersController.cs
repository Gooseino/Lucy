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
    public class UsersController : ApiControllerBase
    {
        private readonly IUserService _service;
        private readonly IAuthorizationService _authorization;

        public UsersController(IUserService service, IAuthorizationService authorization)
        {
            _service = service;
            _authorization = authorization;
        }

        [HttpGet]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationQuery query) =>
            PagedOk(await _service.GetPageAsync(query.Page, query.PageSize));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto is null) return NotFound();

            var access = await _authorization.AuthorizeAsync(User, dto, Policies.OwnerOrAdmin);
            return access.Succeeded ? Ok(dto) : Forbidden(access);
        }

        [HttpPost]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Create(CreateUserDTO dto)
        {
            var result = await _service.CreateAsync(dto);
            if (!result.IsSuccess) return Failure(result);
            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateUserDTO dto)
        {
            var denied = await CheckEditAccessAsync(id, dto.RoleId);
            return denied ?? NoContentOr(await _service.UpdateAsync(id, dto));
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, PatchUserDTO dto)
        {
            var denied = await CheckEditAccessAsync(id, dto.RoleId);
            return denied ?? NoContentOr(await _service.PatchAsync(id, dto));
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Delete(int id) =>
            NoContentOr(await _service.DeleteAsync(id));

        [HttpPost("{id}/block")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Block(int id)
        {
            if (id == User.GetUserId())
                return Problem(title: "Conflict", detail: "Нельзя заблокировать самого себя", statusCode: StatusCodes.Status409Conflict);
            return NoContentOr(await _service.SetActiveAsync(id, false));
        }

        [HttpPost("{id}/unblock")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<IActionResult> Unblock(int id) =>
            NoContentOr(await _service.SetActiveAsync(id, true));

        private async Task<IActionResult?> CheckEditAccessAsync(int id, int? newRoleId)
        {
            var user = await _service.GetByIdAsync(id);
            if (user is null) return NotFound();

            var access = await _authorization.AuthorizeAsync(User, user, Policies.OwnerOrAdmin);
            if (!access.Succeeded) return Forbidden(access);

            if (newRoleId is not null && newRoleId != user.RoleId && !User.IsAdmin())
                return Forbidden("Менять роль может только администратор");

            return null;
        }
    }
}
