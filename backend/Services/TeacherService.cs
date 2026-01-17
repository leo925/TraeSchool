using TraeSchool.Contexts;
using TraeSchool.DTOs;
using TraeSchool.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace TraeSchool.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly SchoolContext _context;
        private readonly IMapper _mapper;
        
        public TeacherService(SchoolContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        
        public async Task<IEnumerable<TeacherDto>> GetAllTeachersAsync()
        {
            Log.Information("Getting all teachers");
            var teachers = await _context.Teachers.ToListAsync();
            return _mapper.Map<IEnumerable<TeacherDto>>(teachers);
        }
        
        public async Task<TeacherDto> GetTeacherByIdAsync(int id)
        {
            Log.Information("Getting teacher with id: {Id}", id);
            var teacher = await _context.Teachers.FindAsync(id);
            return _mapper.Map<TeacherDto>(teacher);
        }
        
        public async Task<TeacherDto> CreateTeacherAsync(TeacherDto teacherDto)
        {
            Log.Information("Creating new teacher: {FirstName} {LastName}", teacherDto.FirstName, teacherDto.LastName);
            var teacher = _mapper.Map<Teacher>(teacherDto);
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
            return _mapper.Map<TeacherDto>(teacher);
        }
        
        public async Task<TeacherDto> UpdateTeacherAsync(int id, TeacherDto teacherDto)
        {
            Log.Information("Updating teacher with id: {Id}", id);
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return null;
                
            _mapper.Map(teacherDto, teacher);
            await _context.SaveChangesAsync();
            return _mapper.Map<TeacherDto>(teacher);
        }
        
        public async Task<bool> DeleteTeacherAsync(int id)
        {
            Log.Information("Deleting teacher with id: {Id}", id);
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return false;
                
            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
            return true;
        }
    }
    
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllTeachersAsync();
        Task<TeacherDto> GetTeacherByIdAsync(int id);
        Task<TeacherDto> CreateTeacherAsync(TeacherDto teacherDto);
        Task<TeacherDto> UpdateTeacherAsync(int id, TeacherDto teacherDto);
        Task<bool> DeleteTeacherAsync(int id);
    }
}