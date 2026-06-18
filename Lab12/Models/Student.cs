namespace Lab12.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public bool IsEnabled { get; set; } = true;

        public ICollection<Enrollment>? Enrollments { get; set; } = new List<Enrollment>();
    }
}
