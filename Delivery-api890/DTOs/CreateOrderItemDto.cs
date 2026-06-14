using System.ComponentModel.DataAnnotations;

namespace Delivery_api890.DTOs
{
    public class CreateOrderItemDto
    {
        [Required] public string ProductName { get; set; } = "";
        [Required][Range(1, 100)] public int Quantity { get; set; }
    }
}
