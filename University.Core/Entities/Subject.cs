using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.Core.Entities;
public class Subject
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Credits { get; set; } = 3;
    public ICollection<Professor> Professors { get; set; } = new List<Professor>();

    public ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
}