using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Core.Entities;

namespace University.Application.Common.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<StudentEnrollment?> GetByIdAsync(int id);
        Task<IEnumerable<StudentEnrollment>> GetByStudentIdAsync(int studentId);
        Task AddAsync(StudentEnrollment enrollment);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
