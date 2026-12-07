namespace API1.DTOs
{
    public class CartItemDTO
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; }

        public ProductDTO? Product { get; set; }
    }
}
