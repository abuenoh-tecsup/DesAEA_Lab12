namespace Lab12.Dtos.Request
{
    public class EnrollmentRequestV1
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
