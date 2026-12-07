using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class CreateOrderDTO
    {
        public int UserId { get; set; }

        public int StatusId { get; set; }

        public decimal TotalAmount { get; set; }

        [MaxLength(200)]
        public string DeliveryAddress { get; set; } = null!;
    }
}
