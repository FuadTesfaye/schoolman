using System.Collections.Generic;

namespace StudentService.Domain
{
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
