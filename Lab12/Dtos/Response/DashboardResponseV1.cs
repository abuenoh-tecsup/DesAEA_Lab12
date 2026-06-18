namespace Lab12.Dtos.Response
{
    public class DashboardResponseV1
    {
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalPayments { get; set; }
        public decimal TotalAmountPaid { get; set; }
    }
}
