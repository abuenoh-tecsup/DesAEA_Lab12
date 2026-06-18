namespace Lab12.Dtos.Response
{
    public class CourseResponseV1
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int DurationHours { get; set; }
        public int InstructorId { get; set; }
        public string? InstructorName { get; set; }
    }
}
