using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class UpdateOrderDTO
    {
        public required int UserId { get; set; }

        public required int StatusId { get; set; }

        public required decimal TotalAmount { get; set; }

        [MaxLength(200)]
        public required string DeliveryAddress { get; set; }
    }
}
