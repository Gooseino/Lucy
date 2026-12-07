using System.ComponentModel.DataAnnotations;

namespace API1.DTOs;

public sealed class CartQuantityDTO
{
    [Range(0, int.MaxValue)]
    public required int Quantity { get; set; }
}
