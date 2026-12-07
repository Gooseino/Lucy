using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class PatchOrderStatusDTO
    {
        [MaxLength(30)]
        public string? StatusName { get; set; }
    }
}
