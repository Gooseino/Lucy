using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class ReservationRepository : Repository<Reservation>
    {
        public ReservationRepository(VsropClothingContext context) : base(context)
        {
        }

        protected override IQueryable<Reservation> Query() => Set
            .Include(r => r.Product).ThenInclude(p => p.Category)
            .Include(r => r.User).ThenInclude(u => u.Role);
    }
}
