namespace Lab12.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int EnrollmentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }

        public Enrollment? Enrollment { get; set; }
    }
}
