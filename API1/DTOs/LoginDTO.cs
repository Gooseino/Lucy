using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class LoginDTO
    {
        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}
