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
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StudentEnrollment?> GetByIdAsync(int id) =>
            await _context.StudentEnrollments
                .Include(e => e.Student)
                .ThenInclude(s => s.Enrollments)
                .Include(e => e.Subject)
                .ThenInclude(c => c.Professors)
                .FirstOrDefaultAsync(e => e.Id == id);

        public async Task<IEnumerable<StudentEnrollment>> GetByStudentIdAsync(int studentId) =>
            await _context.StudentEnrollments
                .Include(e => e.Subject)
                .ThenInclude(c => c.Professors)
                .Where(e => e.StudentId == studentId)
                .ToListAsync();

        public async Task AddAsync(StudentEnrollment enrollment)
        {
            _context.StudentEnrollments.Add(enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var enrollment = await _context.StudentEnrollments.FindAsync(id);
            if (enrollment != null)
            {
                _context.StudentEnrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
            }
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
