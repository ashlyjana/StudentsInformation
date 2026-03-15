namespace StudentsInformation.Models
{
    public class Course
    {
        public Guid CourseId { get; set; }
        public required string Code { get; set; }
        public required string Title { get; set; }
        public string Unit { get; set; }

        // Navigation properties
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Section> Sections { get; set; }
    }
}
