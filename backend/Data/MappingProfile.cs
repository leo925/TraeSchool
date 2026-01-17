using AutoMapper;
using TraeSchool.DTOs;
using TraeSchool.Models;

namespace TraeSchool.Data
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Teacher mappings
            CreateMap<Teacher, TeacherDto>().ReverseMap();
            
            // Guardian mappings
            CreateMap<Guardian, GuardianDto>().ReverseMap();
            
            // Class mappings
            CreateMap<Class, ClassDto>()
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => $"{src.Teacher.FirstName} {src.Teacher.LastName}"))
                .ReverseMap();
            
            // Student mappings
            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => src.Class.Name))
                .ForMember(dest => dest.GuardianName, opt => opt.MapFrom(src => $"{src.Guardian.FirstName} {src.Guardian.LastName}"))
                .ReverseMap();
        }
    }
}