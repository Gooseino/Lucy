using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class CreateCartItemDTO
    {
        public int CartId { get; set; }

        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
