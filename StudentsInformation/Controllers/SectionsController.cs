using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsInformation.Data;
using StudentsInformation.Models;


namespace StudentsInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SectionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/sections
        [HttpGet]
        public IActionResult GetSections()
        {
            var sections = _context.Sections
                .Include(s => s.Course)
                .Include(s => s.Instructor)
                .ThenInclude(i => i.Department)
                .ToList();
            return Ok(sections);
        }

        // GET: api/sections/{id}
        [HttpGet("{id}")]
        public IActionResult GetSection(Guid id)
        {
            var section = _context.Sections
                .Include(s => s.Course)
                .Include(s => s.Instructor)
                .ThenInclude(i => i.Department)
                .FirstOrDefault(s => s.SectionId == id);

            if (section == null)
            {
                return NotFound($"Section with ID {id} not found.");
            }

            return Ok(section);
        }

        // POST: api/sections
        [HttpPost]
        public IActionResult CreateSection([FromBody] Section section)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if course exists
            var course = _context.Courses.Find(section.CourseId);
            if (course == null)
            {
                return BadRequest($"Course with ID {section.CourseId} does not exist.");
            }

            // Check if instructor exists
            var instructor = _context.Instructors.Find(section.InstructorId);
            if (instructor == null)
            {
                return BadRequest($"Instructor with ID {section.InstructorId} does not exist.");
            }

            // Check for duplicate section code
            var existingSection = _context.Sections
                .FirstOrDefault(s => s.SectionCode == section.SectionCode);

            if (existingSection != null)
            {
                return BadRequest($"Section with code {section.SectionCode} already exists.");
            }

            if (section.SectionId == Guid.Empty)
            {
                section.SectionId = Guid.NewGuid();
            }

            _context.Sections.Add(section);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetSection), new { id = section.SectionId }, section);
        }

        // PUT: api/sections/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateSection(Guid id, [FromBody] Section section)
        {
            if (id != section.SectionId)
            {
                return BadRequest("ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingSection = _context.Sections.Find(id);
            if (existingSection == null)
            {
                return NotFound($"Section with ID {id} not found.");
            }

            // Check if course exists if changed
            if (existingSection.CourseId != section.CourseId)
            {
                var course = _context.Courses.Find(section.CourseId);
                if (course == null)
                {
                    return BadRequest($"Course with ID {section.CourseId} does not exist.");
                }
            }

            // Check if instructor exists if changed
            if (existingSection.InstructorId != section.InstructorId)
            {
                var instructor = _context.Instructors.Find(section.InstructorId);
                if (instructor == null)
                {
                    return BadRequest($"Instructor with ID {section.InstructorId} does not exist.");
                }
            }

            // Check for duplicate section code if changed
            if (existingSection.SectionCode != section.SectionCode)
            {
                var duplicateSection = _context.Sections
                    .FirstOrDefault(s => s.SectionCode == section.SectionCode);

                if (duplicateSection != null)
                {
                    return BadRequest($"Section with code {section.SectionCode} already exists.");
                }
            }

            existingSection.SectionCode = section.SectionCode;
            existingSection.CourseId = section.CourseId;
            existingSection.InstructorId = section.InstructorId;
            existingSection.Room = section.Room;
            existingSection.Schedule = section.Schedule;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/sections/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteSection(Guid id)
        {
            var section = _context.Sections.Find(id);
            if (section == null)
            {
                return NotFound($"Section with ID {id} not found.");
            }

            _context.Sections.Remove(section);
            _context.SaveChanges();

            return NoContent();
        }

        // GET: api/sections/bycourse/{courseId}
        [HttpGet("bycourse/{courseId}")]
        public IActionResult GetSectionsByCourse(Guid courseId)
        {
            var sections = _context.Sections
                .Include(s => s.Instructor)
                .Where(s => s.CourseId == courseId)
                .ToList();

            if (!sections.Any())
            {
                return NotFound($"No sections found for course with ID {courseId}.");
            }

            return Ok(sections);
        }

        // GET: api/sections/byinstructor/{instructorId}
        [HttpGet("byinstructor/{instructorId}")]
        public IActionResult GetSectionsByInstructor(Guid instructorId)
        {
            var sections = _context.Sections
                .Include(s => s.Course)
                .Where(s => s.InstructorId == instructorId)
                .ToList();

            if (!sections.Any())
            {
                return NotFound($"No sections found for instructor with ID {instructorId}.");
            }

            return Ok(sections);
        }
    }
}