namespace AheraTaera.Domain
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = "";
        public int Age { get; set; }
        public string? Phone { get; set; }
        public string Email { get; set; } = "";
        public string? City { get; set; }
        public string? Address { get; set; }
        public DateTime RegisteredAt { get; set; }
        public string Password { get; set; } = "";
    
    }
}
