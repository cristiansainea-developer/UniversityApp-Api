using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.Core.Entities
{
    public class StudentEnrollment
    {

        public int Id { get; set; }

        public int StudentId { get; set; }
        public int SubjectId { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public Student? Student { get; set; }
        public Subject? Subject { get; set; }

    }
}
