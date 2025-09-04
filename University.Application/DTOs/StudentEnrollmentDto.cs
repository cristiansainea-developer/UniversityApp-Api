using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.Application.DTOs
{
    public class StudentEnrollmentDto
    {
        public int StudentId { get; set; }      // <--- agregar
        public int SubjectId { get; set; }
        public DateTime EnrolledAt { get; set; }

        
    }
}
