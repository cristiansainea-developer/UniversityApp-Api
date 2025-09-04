using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Application.DTOs;
using University.Application.DTOs.Responses;

namespace University.Application.Interfaces
{
    public interface IEnrollmentService
    {
        Task<ApiResponse<List<StudentEnrollmentDto>>> EnrollStudentAsync(int studentId, List<int> courseIds);
        
    }
}

