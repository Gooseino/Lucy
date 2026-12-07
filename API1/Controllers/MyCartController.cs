using API1.Auth;
using API1.DTOs;
using API1.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API1.Controllers;

[ApiVersionNeutral]
[ApiController]
[Authorize]
[Route("api/cart")]
public class MyCartController(ICartService carts) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await carts.GetMineAsync(User.GetUserId()!.Value));

    [HttpPut("items/{productId:int:min(1)}")]
    public async Task<IActionResult> SetQuantity(int productId, CartQuantityDTO dto) =>
        NoContentOr(await carts.SetQuantityAsync(User.GetUserId()!.Value, productId, dto.Quantity));
}
