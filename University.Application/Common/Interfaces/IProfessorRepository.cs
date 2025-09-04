using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.Core.Entities;

namespace University.Application.Common.Interfaces
{
    public interface IProfessorRepository
    {
        Task<Professor?> GetByIdAsync(int id);
        Task<IEnumerable<Professor>> GetAllAsync();
    }
}
