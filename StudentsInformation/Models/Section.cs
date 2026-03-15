namespace StudentsInformation.Models
{
    public class Section
    {
        public Guid SectionId { get; set; }
        public required string SectionCode { get; set; }
        public Guid CourseId { get; set; }
        public Guid InstructorId { get; set; }
        public required string Room {  get; set; }
        public required string Schedule {  get; set; }

        // Navigation properties
        public Course Course { get; set; }
        public Instructor Instructor { get; set; }
    }
}
