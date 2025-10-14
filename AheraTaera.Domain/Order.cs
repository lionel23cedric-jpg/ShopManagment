namespace AheraTaera.Domain
{
    public class Order
    {
        public int OrderId { get; set; }    
        public int CustomerId { get; set; }  
        public DateTime PlacedAt { get; set; }
        public string Status { get; set; } = "Pending";
        public Customer? Customer { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}
