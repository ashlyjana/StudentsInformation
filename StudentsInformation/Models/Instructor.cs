namespace StudentsInformation.Models
{
    public class Instructor
    {
        public Guid InstructorId { get; set; }
        public int EmployeeNo { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public Guid DepartmentId {  get; set; }

        // Navigation properties
        public Department Department { get; set; }
        public ICollection<Section> Sections { get; set; }
    }
}
