using StudentService.Domain;

namespace StudentService.Application;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetStudents();
    Task<Student> GetStudent(int id);
    Task<Student> AddStudent(Student student);
    Task<Student> UpdateStudent(Student student);
    Task DeleteStudent(int id);
}
