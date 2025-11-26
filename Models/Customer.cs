namespace DropshippingAPI.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ShippingAddress { get; set; }
        public DateTime RegisteredAt { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}