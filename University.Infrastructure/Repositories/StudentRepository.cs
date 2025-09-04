using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Application.Common.Interfaces;
using University.Core.Entities;
using University.Infrastructure.Persistence;

namespace University.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetByIdAsync(int id) =>
            await _context.Students
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Subject)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<IEnumerable<Student>> GetAllAsync() =>
                     await _context.Students
                  .Include(s => s.User)          // <--- aquí cargas User
                  .Include(s => s.Enrollments)   // <--- si quieres los enrollments también
                  .ToListAsync();

        public async Task AddAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> HasExceededMaxCoursesAsync(int studentId)
        {
            var count = await _context.StudentEnrollments
                .CountAsync(e => e.StudentId == studentId);

            return count >= 3; // regla de negocio
        }

        public async Task<List<Student>> GetClassmatesAsync(int studentId, int subjectId)
        {
            return await _context.StudentEnrollments
                .Where(e => e.SubjectId == subjectId && e.StudentId != studentId)
                .Select(e => e.Student!)
                .ToListAsync();
        }

       

            public async Task<Student?> GetStudentByEmailAsync(string email)
        {
            return await _context.Students
                .Include(s => s.User)          
                .Include(s => s.Enrollments)   
                .FirstOrDefaultAsync(s => s.User.Email == email);
        }

    }
}
