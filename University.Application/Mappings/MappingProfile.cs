using AutoMapper;
using University.Core.Entities;
using University.Application.DTOs;

namespace University.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<StudentEnrollment, StudentEnrollmentDto>()
     .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentId))
     .ForMember(dest => dest.SubjectId, opt => opt.MapFrom(src => src.SubjectId))
     .ForMember(dest => dest.EnrolledAt, opt => opt.MapFrom(src => src.EnrolledAt));

            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.FullName,
                           opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Email,
                           opt => opt.MapFrom(src => src.User != null ? src.User.Email : string.Empty))
                .ForMember(dest => dest.Enrollments,
                           opt => opt.MapFrom(src => src.Enrollments)); // ahora usa StudentEnrollment -> StudentEnrollmentDto

        }
    }
}
