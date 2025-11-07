using MediatR;
using StudentService.Application;
using StudentService.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace StudentService.Application.Commands.RegisterStudent
{
    public class RegisterStudentCommandHandler : IRequestHandler<RegisterStudentCommand, int>
    {
        private readonly IStudentRepository _studentRepository;

        public RegisterStudentCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<int> Handle(RegisterStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                Name = request.Name,
                Email = request.Email
            };

            var createdStudent = await _studentRepository.AddStudent(student);
            return createdStudent.Id;
        }
    }
}
