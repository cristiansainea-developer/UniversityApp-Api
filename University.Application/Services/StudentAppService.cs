using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using University.Application.Common.Interfaces;
using University.Application.DTOs;
using University.Application.DTOs.Responses;
using University.Application.Interfaces;
using University.Core.Entities;


namespace MyApp.Application.Services
{
    public class StudentAppService : IStudentAppService
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepo;


        public StudentAppService(
            IStudentRepository studentRepo,
            IEnrollmentService enrollmentService,
             IUserRepository userRepo,
            IMapper mapper)
        {
            _studentRepo = studentRepo;
            _enrollmentService = enrollmentService;
            _mapper = mapper;
            _userRepo = userRepo;
        }

        public async Task<StudentDto> RegisterStudentAsync(RegisterStudentDto dto)
        {
            var user = new User
            {
                Email = dto.Email,
                Password = dto.Password,
                FullName = dto.FullName,
                Role = "Student",
                CreatedAt = DateTime.UtcNow
            };

            await _userRepo.AddAsync(user);

            var student = new Student
            {
                User = user,
                EnrollmentNumber = dto.EnrollmentNumber,
                CreatedAt = DateTime.UtcNow
            };

            await _studentRepo.AddAsync(student);

            // SaveChanges debería estar en un UnitOfWork (Infra), 
            // o lo llamas en repositorio al final.
            return _mapper.Map<StudentDto>(student);
        }

        public async Task<ApiResponse<List<StudentEnrollmentDto>>> EnrollStudentAsync(EnrollmentDto dto)
        {
               foreach (var subjectId in dto.SubjectIds)
            {
                await _enrollmentService.EnrollStudentAsync(dto.StudentId, dto.SubjectIds);
            }
        
            return await _enrollmentService.EnrollStudentAsync(dto.StudentId, dto.SubjectIds);
        }

        public async Task<List<StudentDto>> GetAllStudentsAsync()
        {
            var students = await _studentRepo.GetAllAsync();
            return _mapper.Map<List<StudentDto>>(students);
        }
        public async Task<List<StudentDto>> GetClassmatesAsync(int studentId, int subjectId)
        {
            var classmates = await _studentRepo.GetClassmatesAsync(studentId, subjectId);
            return _mapper.Map<List<StudentDto>>(classmates); 
        }

        
        public async Task<StudentDto> GetStudentByEmailAsync(string email)
        {
            var student = await _studentRepo.GetStudentByEmailAsync(email);
            if (student == null) return null;

            return _mapper.Map<StudentDto>(student);



        }

    }
}
