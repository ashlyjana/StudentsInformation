namespace StudentsInformation.Models
{
    public class Student
    {
        public Guid StudentId { get; set; }
        public int StudentNo { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public required string Email { get; set; }

        //Navigation 
        public ICollection<Enrollment> Enrollments { get; set; }

    }
}
