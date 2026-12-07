using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class OrderItemRepository : Repository<OrderItem>
    {
        public OrderItemRepository(VsropClothingContext context) : base(context)
        {
        }

        protected override IQueryable<OrderItem> Query() => Set
            .Include(i => i.Product).ThenInclude(p => p.Category);
    }
}
