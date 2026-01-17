using TraeSchool.DTOs;
using TraeSchool.Services;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace TraeSchool.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        
        public TeachersController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }
        
        // GET: api/Teachers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeacherDto>>> GetTeachers()
        {
            Log.Information("Received GET request for all teachers");
            var teachers = await _teacherService.GetAllTeachersAsync();
            return Ok(teachers);
        }
        
        // GET: api/Teachers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherDto>> GetTeacher(int id)
        {
            Log.Information("Received GET request for teacher with id: {Id}", id);
            var teacher = await _teacherService.GetTeacherByIdAsync(id);
            if (teacher == null)
            {
                Log.Warning("Teacher with id: {Id} not found", id);
                return NotFound();
            }
            return Ok(teacher);
        }
        
        // POST: api/Teachers
        [HttpPost]
        public async Task<ActionResult<TeacherDto>> PostTeacher(TeacherDto teacherDto)
        {
            Log.Information("Received POST request to create new teacher");
            var createdTeacher = await _teacherService.CreateTeacherAsync(teacherDto);
            return CreatedAtAction(nameof(GetTeacher), new { id = createdTeacher.Id }, createdTeacher);
        }
        
        // PUT: api/Teachers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTeacher(int id, TeacherDto teacherDto)
        {
            Log.Information("Received PUT request to update teacher with id: {Id}", id);
            var updatedTeacher = await _teacherService.UpdateTeacherAsync(id, teacherDto);
            if (updatedTeacher == null)
            {
                Log.Warning("Teacher with id: {Id} not found for update", id);
                return NotFound();
            }
            return NoContent();
        }
        
        // DELETE: api/Teachers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            Log.Information("Received DELETE request for teacher with id: {Id}", id);
            var deleted = await _teacherService.DeleteTeacherAsync(id);
            if (!deleted)
            {
                Log.Warning("Teacher with id: {Id} not found for deletion", id);
                return NotFound();
            }
            return NoContent();
        }
    }
}