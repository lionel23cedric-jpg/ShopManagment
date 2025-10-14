namespace AheraTaera.Domain
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }    
        public int OrderId { get; set; }        
        public int ProductId { get; set; }      
        public int Quantity { get; set; }
        public int UnitPriceCents { get; set; } 

        public Product? Product { get; set; }
    }
}
