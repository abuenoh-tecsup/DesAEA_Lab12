namespace Lab12.Dtos.Request
{
    public class CourseRequestV1
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int DurationHours { get; set; }
        public int InstructorId { get; set; }
    }
}
