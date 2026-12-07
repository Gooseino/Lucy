using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class UpdateRoleDTO
    {
        [MaxLength(30)]
        public required string RoleName { get; set; }
    }
}
