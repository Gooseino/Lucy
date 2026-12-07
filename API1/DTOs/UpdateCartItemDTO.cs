using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class UpdateCartItemDTO
    {
        public required int CartId { get; set; }

        public required int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public required int Quantity { get; set; }
    }
}
