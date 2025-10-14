namespace AheraTaera.Domain
{
    public class PaymentRecord   
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string Method { get; set; } = "";
        public int AmountCents { get; set; }
        public DateTime PaidAt { get; set; }
        public string BillNumber { get; set; } = "";
    }
}
