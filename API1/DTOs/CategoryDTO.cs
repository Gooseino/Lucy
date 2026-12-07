namespace API1.DTOs
{
    public class CategoryDTO
    {
        public int Id { get; set; }

        public string CategoryName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
