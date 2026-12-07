using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class UpdateOrderStatusDTO
    {
        [MaxLength(30)]
        public required string StatusName { get; set; }
    }
}
