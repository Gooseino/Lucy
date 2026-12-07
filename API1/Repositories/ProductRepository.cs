using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class ProductRepository : Repository<Product>
    {
        public ProductRepository(VsropClothingContext context) : base(context)
        {
        }

        protected override IQueryable<Product> Query() => Set
            .Include(p => p.Category);
    }
}
