using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsInformation.Data;
using StudentsInformation.Models;

namespace StudentsInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = _context.Students
                .Include(s => s.Enrollments)
                .ToList();
            return Ok(students);
        }

        // GET: api/students/{id}
        [HttpGet("{id}")]
        public IActionResult GetStudent(Guid id)
        {
            var student = _context.Students
                .Include(s => s.Enrollments)
                .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult CreateStudent([FromBody] Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Generate new Guid if not provided
            if (student.StudentId == Guid.Empty)
            {
                student.StudentId = Guid.NewGuid();
            }

            _context.Students.Add(student);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, student);
        }

        // PUT: api/students/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(Guid id, [FromBody] Student student)
        {
            if (id != student.StudentId)
            {
                return BadRequest("ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingStudent = _context.Students.Find(id);
            if (existingStudent == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            // Update properties
            existingStudent.StudentNo = student.StudentNo;
            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            existingStudent.Gender = student.Gender;
            existingStudent.BirthDate = student.BirthDate;
            existingStudent.Email = student.Email;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(Guid id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            _context.Students.Remove(student);
            _context.SaveChanges();

            return NoContent();
        }

        // GET: api/students/{id}/enrollments
        [HttpGet("{id}/enrollments")]
        public IActionResult GetStudentEnrollments(Guid id)
        {
            var student = _context.Students
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            return Ok(student.Enrollments);
        }
    }
}