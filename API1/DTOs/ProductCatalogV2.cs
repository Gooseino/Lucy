namespace API1.DTOs
{
    public class ProductCatalogV2
    {
        public ProductPageV2 Page { get; set; } = new();

        public List<ProductCardV2> Products { get; set; } = new();

        public static ProductCatalogV2 From(PagedResult<ProductDTO> page, int pageNumber, int pageSize) =>
            new()
            {
                Page = new ProductPageV2
                {
                    Number = pageNumber,
                    Size = pageSize,
                    Total = page.TotalCount
                },
                Products = page.Items.Select(ToCard).ToList()
            };

        private static ProductCardV2 ToCard(ProductDTO dto) => new()
        {
            Product = new ProductDetailsV2
            {
                Id = dto.Id,
                Name = dto.ProductName,
                Size = dto.Size,
                Color = dto.Color,
                CreatedAt = dto.CreatedAt,
                Category = dto.Category is null
                    ? null
                    : new ProductCategoryV2
                    {
                        Id = dto.Category.Id,
                        Name = dto.Category.CategoryName
                    }
            },
            Pricing = new ProductPricingV2
            {
                Value = dto.Price,
                Currency = "RUB"
            },
            Availability = new ProductAvailabilityV2
            {
                InStock = dto.StockQuantity > 0,
                Quantity = dto.StockQuantity
            },
            Media = new ProductMediaV2
            {
                Primary = dto.ImagePath,
                Alternate = dto.ImagePath1
            }
        };
    }

    public class ProductPageV2
    {
        public int Number { get; set; }

        public int Size { get; set; }

        public int Total { get; set; }
    }

    public class ProductCardV2
    {
        public ProductDetailsV2 Product { get; set; } = new();

        public ProductPricingV2 Pricing { get; set; } = new();

        public ProductAvailabilityV2 Availability { get; set; } = new();

        public ProductMediaV2 Media { get; set; } = new();
    }

    public class ProductDetailsV2
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Size { get; set; } = null!;

        public string? Color { get; set; }

        public DateTime CreatedAt { get; set; }

        public ProductCategoryV2? Category { get; set; }
    }

    public class ProductCategoryV2
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }

    public class ProductPricingV2
    {
        public decimal Value { get; set; }

        public string Currency { get; set; } = "RUB";
    }

    public class ProductAvailabilityV2
    {
        public bool InStock { get; set; }

        public int Quantity { get; set; }
    }

    public class ProductMediaV2
    {
        public string? Primary { get; set; }

        public string? Alternate { get; set; }
    }
}
