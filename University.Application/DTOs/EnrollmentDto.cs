using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.Application.DTOs
{
    public class EnrollmentDto
    {
        public int StudentId { get; set; }
        public List<int> SubjectIds { get; set; } = new();
    }
}
