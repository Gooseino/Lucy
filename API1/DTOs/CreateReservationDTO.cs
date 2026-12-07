using System.ComponentModel.DataAnnotations;
using API1.Auth;

namespace API1.DTOs
{
    public class CreateReservationDTO : IUserOwned
    {
        public int ProductId { get; set; }

        public int UserId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        int IUserOwned.OwnerId => UserId;
    }
}
