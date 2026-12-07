namespace API1.DTOs
{
    public class CreateProductDTO
    {
        public int CategoryId { get; set; }

        public string ProductName { get; set; } = null!;

        public decimal Price { get; set; }

        public string Size { get; set; } = null!;

        public string? Color { get; set; }

        public int StockQuantity { get; set; }

        public string? ImagePath { get; set; }

        public string? ImagePath1 { get; set; }
    }
}
