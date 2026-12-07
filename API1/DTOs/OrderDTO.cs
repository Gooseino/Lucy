namespace API1.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int StatusId { get; set; }

        public DateOnly OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string DeliveryAddress { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public UserDTO? User { get; set; }

        public OrderStatusDTO? Status { get; set; }

        public List<OrderItemDTO> Items { get; set; } = new();
    }
}
