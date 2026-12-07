using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class UpdateOrderItemDTO
    {
        public required int OrderId { get; set; }

        public required int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public required int Quantity { get; set; }

        public required decimal PriceAtTime { get; set; }
    }
}
