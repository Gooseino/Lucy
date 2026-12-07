using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class PatchRoleDTO
    {
        [MaxLength(30)]
        public string? RoleName { get; set; }
    }
}
