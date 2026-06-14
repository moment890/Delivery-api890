using System.ComponentModel.DataAnnotations;

namespace Delivery_api890.DTOs
{
    public class AssignCourierDto
    {
        [Required] public int CourierId { get; set; }
    }
}
