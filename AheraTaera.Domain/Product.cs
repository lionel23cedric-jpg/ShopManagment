namespace AheraTaera.Domain
{
    public class Product
    {
        public int ProductId { get; set; } 
        public string Name { get; set; } = string.Empty;
        public int PriceCents { get; set; } 
        public int Stock { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
