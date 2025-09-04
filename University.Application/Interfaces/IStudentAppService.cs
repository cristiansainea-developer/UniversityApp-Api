using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Application.DTOs;
using University.Application.DTOs.Responses;

namespace University.Application.Interfaces
{
    public interface IStudentAppService
    {
        Task<StudentDto> RegisterStudentAsync(RegisterStudentDto dto);
        Task<ApiResponse<List<StudentEnrollmentDto>>> EnrollStudentAsync(EnrollmentDto dto);

        Task<List<StudentDto>> GetAllStudentsAsync();
        Task<List<StudentDto>> GetClassmatesAsync(int studentId, int subjectId);
        Task<StudentDto> GetStudentByEmailAsync(string email);
    }
}
