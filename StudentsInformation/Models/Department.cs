namespace StudentsInformation.Models
{
    public class Department
    {
        public Guid DepartmentId { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        public string Office {  get; set; }

        // Navigation properties
        public ICollection<Instructor> Instructors { get; set; }
    }
}
