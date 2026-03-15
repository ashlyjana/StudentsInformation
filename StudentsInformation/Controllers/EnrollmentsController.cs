using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsInformation.Data;
using StudentsInformation.Models;

namespace StudentsInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/enrollments
        [HttpGet]
        public IActionResult GetEnrollments()
        {
            var enrollments = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToList();
            return Ok(enrollments);
        }

        // GET: api/enrollments/{id}
        [HttpGet("{id}")]
        public IActionResult GetEnrollment(Guid id)
        {
            var enrollment = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefault(e => e.EnrollmentId == id);

            if (enrollment == null)
            {
                return NotFound($"Enrollment with ID {id} not found.");
            }

            return Ok(enrollment);
        }

        // GET: api/enrollments/bystudent/{studentId}
        [HttpGet("bystudent/{studentId}")]
        public IActionResult GetEnrollmentsByStudent(Guid studentId)
        {
            var enrollments = _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .ToList();

            if (!enrollments.Any())
            {
                return NotFound($"No enrollments found for student with ID {studentId}.");
            }

            return Ok(enrollments);
        }

        // GET: api/enrollments/bycourse/{courseId}
        [HttpGet("bycourse/{courseId}")]
        public IActionResult GetEnrollmentsByCourse(Guid courseId)
        {
            var enrollments = _context.Enrollments
                .Include(e => e.Student)
                .Where(e => e.CourseId == courseId)
                .ToList();

            if (!enrollments.Any())
            {
                return NotFound($"No enrollments found for course with ID {courseId}.");
            }

            return Ok(enrollments);
        }

        // POST: api/enrollments
        [HttpPost]
        public IActionResult CreateEnrollment([FromBody] Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if student exists
            var student = _context.Students.Find(enrollment.StudentId);
            if (student == null)
            {
                return BadRequest($"Student with ID {enrollment.StudentId} does not exist.");
            }

            // Check if course exists
            var course = _context.Courses.Find(enrollment.CourseId);
            if (course == null)
            {
                return BadRequest($"Course with ID {enrollment.CourseId} does not exist.");
            }

            // Check for duplicate enrollment
            var existingEnrollment = _context.Enrollments
                .FirstOrDefault(e => e.StudentId == enrollment.StudentId
                    && e.CourseId == enrollment.CourseId
                    && e.Semester == enrollment.Semester);

            if (existingEnrollment != null)
            {
                return BadRequest("Student is already enrolled in this course for the specified semester.");
            }

            if (enrollment.EnrollmentId == Guid.Empty)
            {
                enrollment.EnrollmentId = Guid.NewGuid();
            }

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetEnrollment), new { id = enrollment.EnrollmentId }, enrollment);
        }

        // PUT: api/enrollments/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateEnrollment(Guid id, [FromBody] Enrollment enrollment)
        {
            if (id != enrollment.EnrollmentId)
            {
                return BadRequest("ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEnrollment = _context.Enrollments.Find(id);
            if (existingEnrollment == null)
            {
                return NotFound($"Enrollment with ID {id} not found.");
            }

            existingEnrollment.Semester = enrollment.Semester;
            existingEnrollment.Grade = enrollment.Grade;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/enrollments/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteEnrollment(Guid id)
        {
            var enrollment = _context.Enrollments.Find(id);
            if (enrollment == null)
            {
                return NotFound($"Enrollment with ID {id} not found.");
            }

            _context.Enrollments.Remove(enrollment);
            _context.SaveChanges();

            return NoContent();
        }
    }
}