namespace Lab12.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Specialty { get; set; }
        public string? Email { get; set; }
        public bool IsEnabled { get; set; } = true;

        public ICollection<Course>? Courses { get; set; } = new List<Course>();
    }
}
