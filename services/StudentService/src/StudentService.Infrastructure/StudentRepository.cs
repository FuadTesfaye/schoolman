using StudentService.Application;
using StudentService.Domain;

namespace StudentService.Infrastructure;

public class StudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new List<Student>();
    private int _nextId = 1;

    public StudentRepository()
    {
        AddStudent(new Student { Name = "Alice", Email = "alice@example.com" });
        AddStudent(new Student { Name = "Bob", Email = "bob@example.com" });
    }

    public Task<IEnumerable<Student>> GetStudents()
    {
        return Task.FromResult<IEnumerable<Student>>(_students);
    }

    public Task<Student> GetStudent(int id)
    {
        return Task.FromResult(_students.FirstOrDefault(s => s.Id == id));
    }

    public Task<Student> AddStudent(Student student)
    {
        student.Id = _nextId++;
        _students.Add(student);
        return Task.FromResult(student);
    }

    public Task<Student> UpdateStudent(Student student)
    {
        var existingStudent = _students.FirstOrDefault(s => s.Id == student.Id);
        if (existingStudent != null)
        {
            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
        }
        return Task.FromResult(existingStudent);
    }

    public Task DeleteStudent(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            _students.Remove(student);
        }
        return Task.CompletedTask;
    }
}
