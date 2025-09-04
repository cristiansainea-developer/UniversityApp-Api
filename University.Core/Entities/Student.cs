using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University.Core.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? EnrollmentNumber { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
        public ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
    }

}

