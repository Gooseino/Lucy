using System.ComponentModel.DataAnnotations;

namespace API1.DTOs
{
    public class CreateOrderStatusDTO
    {
        [MaxLength(30)]
        public string StatusName { get; set; } = null!;
    }
}
