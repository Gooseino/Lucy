using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class CartRepository : Repository<Cart>
    {
        public CartRepository(VsropClothingContext context) : base(context)
        {
        }

        protected override IQueryable<Cart> Query() => Set
            .Include(c => c.User).ThenInclude(u => u.Role)
            .Include(c => c.CartItems).ThenInclude(i => i.Product).ThenInclude(p => p.Category);
    }
}
