namespace API1.DTOs
{
    public class OrderItemDTO
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal PriceAtTime { get; set; }

        public DateTime CreatedAt { get; set; }

        public ProductDTO? Product { get; set; }
    }
}
