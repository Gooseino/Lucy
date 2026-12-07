using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class CreateUserDTO
    {
        public int RoleId { get; set; }

        [MaxLength(50)]
        public string Username { get; set; } = null!;

        [MinLength(6)]
        [MaxLength(72)]
        public string Password { get; set; } = null!;

        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [MaxLength(20)]
        public string? Phone { get; set; }
    }
}
