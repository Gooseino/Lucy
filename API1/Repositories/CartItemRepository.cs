using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class CartItemRepository : Repository<CartItem>
    {
        public CartItemRepository(VsropClothingContext context) : base(context)
        {
        }

        protected override IQueryable<CartItem> Query() => Set
            .Include(i => i.Product).ThenInclude(p => p.Category);
    }
}
