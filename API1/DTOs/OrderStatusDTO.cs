namespace API1.DTOs
{
    public class OrderStatusDTO
    {
        public int Id { get; set; }

        public string StatusName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
