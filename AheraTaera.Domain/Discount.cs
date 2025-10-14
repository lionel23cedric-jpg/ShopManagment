namespace AheraTaera.Domain
{
    public class Discount
    {
        public int DiscountId { get; set; }
        public int OrderId { get; set; }
        public string Rule { get; set; } = "";
        public double Percentage { get; set; }
        public int AppliedCents { get; set; }
    }
}
