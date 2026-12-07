using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class PatchOrderItemDTO
    {
        public int? OrderId { get; set; }

        public int? ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int? Quantity { get; set; }

        public decimal? PriceAtTime { get; set; }
    }
}
