using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Core.Entities;

namespace University.Application.Common.Interfaces
{
    public interface IStudentRepository
    {
        Task<Student?> GetByIdAsync(int id);
        Task<IEnumerable<Student>> GetAllAsync();
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
        Task<List<Student>> GetClassmatesAsync(int studentId, int subjectId);

        // Reglas específicas de negocio
        Task<bool> HasExceededMaxCoursesAsync(int studentId);
        
        Task<Student?> GetStudentByEmailAsync(string email);
    }
}
