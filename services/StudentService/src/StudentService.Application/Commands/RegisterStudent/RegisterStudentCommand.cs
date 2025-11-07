using MediatR;

namespace StudentService.Application.Commands.RegisterStudent
{
    public class RegisterStudentCommand : IRequest<int>
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}
