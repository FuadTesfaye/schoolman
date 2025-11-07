using StudentService.Domain;
using System.Threading.Tasks;

namespace StudentService.Application.Contracts
{
    public interface IStudentRepository
    {
        Task<Student> GetByIdAsync(Guid id);
        Task<Student> AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(Student student);
    }
}
