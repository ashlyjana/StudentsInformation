using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsInformation.Data;
using StudentsInformation.Models;

namespace StudentsInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DepartmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/departments
        [HttpGet]
        public IActionResult GetDepartments()
        {
            var departments = _context.Departments
                .Include(d => d.Instructors)
                .ToList();
            return Ok(departments);
        }

        // GET: api/departments/{id}
        [HttpGet("{id}")]
        public IActionResult GetDepartment(Guid id)
        {
            var department = _context.Departments
                .Include(d => d.Instructors)
                .FirstOrDefault(d => d.DepartmentId == id);

            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            return Ok(department);
        }

        // POST: api/departments
        [HttpPost]
        public IActionResult CreateDepartment([FromBody] Department department)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check for duplicate department code
            var existingDepartment = _context.Departments
                .FirstOrDefault(d => d.Code == department.Code);

            if (existingDepartment != null)
            {
                return BadRequest($"Department with code {department.Code} already exists.");
            }

            if (department.DepartmentId == Guid.Empty)
            {
                department.DepartmentId = Guid.NewGuid();
            }

            _context.Departments.Add(department);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentId }, department);
        }

        // PUT: api/departments/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateDepartment(Guid id, [FromBody] Department department)
        {
            if (id != department.DepartmentId)
            {
                return BadRequest("ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingDepartment = _context.Departments.Find(id);
            if (existingDepartment == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            // Check for duplicate code if changed
            if (existingDepartment.Code != department.Code)
            {
                var duplicateDepartment = _context.Departments
                    .FirstOrDefault(d => d.Code == department.Code);

                if (duplicateDepartment != null)
                {
                    return BadRequest($"Department with code {department.Code} already exists.");
                }
            }

            existingDepartment.Code = department.Code;
            existingDepartment.Name = department.Name;
            existingDepartment.Office = department.Office;

            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/departments/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteDepartment(Guid id)
        {
            var department = _context.Departments.Find(id);
            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            // Check if department has instructors
            var hasInstructors = _context.Instructors.Any(i => i.DepartmentId == id);
            if (hasInstructors)
            {
                return BadRequest("Cannot delete department with assigned instructors.");
            }

            _context.Departments.Remove(department);
            _context.SaveChanges();

            return NoContent();
        }

        // GET: api/departments/{id}/instructors
        [HttpGet("{id}/instructors")]
        public IActionResult GetDepartmentInstructors(Guid id)
        {
            var department = _context.Departments
                .Include(d => d.Instructors)
                .FirstOrDefault(d => d.DepartmentId == id);

            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }

            return Ok(department.Instructors);
        }
    }
}