namespace API1.DTOs
{
    public class CartDTO
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public DateOnly CreatedDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public UserDTO? User { get; set; }

        public List<CartItemDTO> Items { get; set; } = new();
    }
}
