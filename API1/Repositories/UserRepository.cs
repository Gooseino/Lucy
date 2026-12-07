using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Repositories
{
    public class UserRepository : Repository<User>
    {
        public UserRepository(VsropClothingContext context) : base(context)
        {
        }

        protected override IQueryable<User> Query() => Set
            .Include(u => u.Role);
    }
}
