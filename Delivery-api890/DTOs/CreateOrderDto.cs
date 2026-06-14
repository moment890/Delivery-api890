using System.ComponentModel.DataAnnotations;

namespace Delivery_api890.DTOs
{
    public class CreateOrderDto
    {
        [Required] public int CustomerId { get; set; }
        [Required] public List<CreateOrderItemDto> Items { get; set; }
    }
}
