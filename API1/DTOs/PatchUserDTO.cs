using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class PatchUserDTO
    {
        public int? RoleId { get; set; }

        [MaxLength(50)]
        public string? Username { get; set; }

        [MinLength(6)]
        [MaxLength(72)]
        public string? Password { get; set; }

        [EmailAddress]
        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }
    }
}
