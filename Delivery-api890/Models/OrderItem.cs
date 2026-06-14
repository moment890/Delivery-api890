using System.Text.Json.Serialization;

namespace Delivery_api890.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public int OrderId { get; set; }

        [JsonIgnore]
        public Order? Order { get; set; }
    }
}
