namespace DropshippingAPI.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; }
        public string TrackingNumber { get; set; }
    }

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        ProcessingWithSupplier,
        Shipped,
        Delivered,
        Cancelled
    }
}