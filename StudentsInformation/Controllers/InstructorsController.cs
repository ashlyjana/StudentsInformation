using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsInformation.Data;
using StudentsInformation.Models;

namespace StudentsInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InstructorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/instructors
        [HttpGet]
        public IActionResult GetInstructors()
        {
            var instructors = _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Sections)
                .ToList();
            return Ok(instructors);
        }

        // GET: api/instructors/{id}
        [HttpGet("{id}")]
        public IActionResult GetInstructor(Guid id)
        {
            var instructor = _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Sections)
                .ThenInclude(s => s.Course)
                .FirstOrDefault(i => i.InstructorId == id);

            if (instructor == null)
            {
                return NotFound($"Instructor with ID {id} not found.");
            }

            return Ok(instructor);
        }

        // POST: api/instructors
        [HttpPost]
        public IActionResult CreateInstructor([FromBody] Instructor instructor)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if department exists
            var department = _context.Departments.Find(instructor.DepartmentId);
            if (department == null)
            {
                return BadRequest($"Department with ID {instructor.DepartmentId} does not exist.");
            }

            if (instructor.InstructorId == Guid.Empty)
            {
                instructor.InstructorId = Guid.NewGuid();
            }

            _context.Instructors.Add(instructor);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetInstructor), new { id = instructor.InstructorId }, instructor);
        }

        // PUT: api/instructors/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateInstructor(Guid id, [FromBody] Instructor instructor)
        {
            if (id != instructor.InstructorId)
            {
                return BadRequest("ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingInstructor = _context.Instructors.Find(id);
            if (existingInstructor == null)
            {
                return NotFound($"Instructor with ID {id} not found.");
            }

            // Check if department exists if changed
            if (existingInstructor.DepartmentId != instructor.DepartmentId)
            {
                var department = _context.Departments.Find(instructor.DepartmentId);
                if (department == null)
                {
                    return BadRequest($"Department with ID {instructor.DepartmentId} does not exist.");
                }
            }

            existingInstructor.EmployeeNo = instructor.EmployeeNo;
            existingInstructor.FirstName = instructor.FirstName;
            existingInstructor.LastName = instructor.LastName;
            existingInstructor.Email = instructor.Email;
            existingInstructor.DepartmentId = instructor.DepartmentId;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/instructors/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteInstructor(Guid id)
        {
            var instructor = _context.Instructors.Find(id);
            if (instructor == null)
            {
                return NotFound($"Instructor with ID {id} not found.");
            }

            // Check if instructor has sections
            var hasSections = _context.Sections.Any(s => s.InstructorId == id);
            if (hasSections)
            {
                return BadRequest("Cannot delete instructor with assigned sections.");
            }

            _context.Instructors.Remove(instructor);
            _context.SaveChanges();

            return NoContent();
        }
    }
}