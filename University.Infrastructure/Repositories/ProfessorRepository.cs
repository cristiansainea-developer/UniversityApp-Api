using Microsoft.EntityFrameworkCore;
using University.Application.Common.Interfaces;
using University.Core.Entities;
using University.Infrastructure.Persistence;

namespace University.Infrastructure.Repositories
{
    public class ProfessorRepository : IProfessorRepository
    {
        private readonly ApplicationDbContext _context;

        public ProfessorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Professor?> GetByIdAsync(int id) =>
         await _context.Professors
        .Include(p => p.Subjects)
        .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Professor>> GetAllAsync() =>
            await _context.Professors
                .Include(p => p.Subjects)
                .ToListAsync();
    }
}

