using API1.Auth;

namespace API1.DTOs
{
    public class ReservationDTO : IUserOwned
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int UserId { get; set; }

        public int Quantity { get; set; }

        public DateTime ReservedAt { get; set; }

        public DateTime? CancelledAt { get; set; }

        public bool IsActive { get; set; }

        public ProductDTO? Product { get; set; }

        public UserDTO? User { get; set; }

        int IUserOwned.OwnerId => UserId;
    }
}
