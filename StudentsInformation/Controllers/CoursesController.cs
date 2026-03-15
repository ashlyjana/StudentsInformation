using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsInformation.Data;
using StudentsInformation.Models;

namespace StudentsInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/courses
        [HttpGet]
        public IActionResult GetCourses()
        {
            var courses = _context.Courses
                .Include(c => c.Sections)
                .Include(c => c.Enrollments)
                .ToList();
            return Ok(courses);
        }

        // GET: api/courses/{id}
        [HttpGet("{id}")]
        public IActionResult GetCourse(Guid id)
        {
            var course = _context.Courses
                .Include(c => c.Sections)
                .Include(c => c.Enrollments)
                .FirstOrDefault(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }

            return Ok(course);
        }

        // POST: api/courses
        [HttpPost]
        public IActionResult CreateCourse([FromBody] Course course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (course.CourseId == Guid.Empty)
            {
                course.CourseId = Guid.NewGuid();
            }

            _context.Courses.Add(course);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetCourse), new { id = course.CourseId }, course);
        }

        // PUT: api/courses/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateCourse(Guid id, [FromBody] Course course)
        {
            if (id != course.CourseId)
            {
                return BadRequest("ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingCourse = _context.Courses.Find(id);
            if (existingCourse == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }

            existingCourse.Code = course.Code;
            existingCourse.Title = course.Title;
            existingCourse.Unit = course.Unit;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/courses/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(Guid id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return NoContent();
        }
    }
}