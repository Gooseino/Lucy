using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class OrderRepository : Repository<Order>
    {
        public OrderRepository(VsropClothingContext context) : base(context)
        {
        }

        protected override IQueryable<Order> Query() => Set
            .Include(o => o.User).ThenInclude(u => u.Role)
            .Include(o => o.Status)
            .Include(o => o.OrderItems).ThenInclude(i => i.Product).ThenInclude(p => p.Category);
    }
}
