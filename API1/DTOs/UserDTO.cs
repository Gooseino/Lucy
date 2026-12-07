using API1.Auth;

namespace API1.DTOs
{
    public class UserDTO : IUserOwned
    {
        public int Id { get; set; }

        public int RoleId { get; set; }

        public string Username { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Phone { get; set; }

        public DateOnly RegistrationDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        public RoleDTO? Role { get; set; }

        int IUserOwned.OwnerId => Id;
    }
}
