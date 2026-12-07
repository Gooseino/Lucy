using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class UpdateUserDTO
    {
        public required int RoleId { get; set; }

        [MaxLength(50)]
        public required string Username { get; set; }

        [MinLength(6)]
        [MaxLength(72)]
        public required string Password { get; set; }

        [EmailAddress]
        [MaxLength(100)]
        public required string Email { get; set; }

        [MaxLength(20)]
        public required string? Phone { get; set; }
    }
}
