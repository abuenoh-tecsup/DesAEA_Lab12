namespace Lab12.Dtos.Request
{
    public class PaymentRequestV1
    {
        public int EnrollmentId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
    }
}
