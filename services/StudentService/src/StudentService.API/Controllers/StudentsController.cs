using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentService.Application.Commands.RegisterStudent;
using System.Threading.Tasks;

namespace StudentService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterStudent([FromBody] RegisterStudentCommand command)
        {
            var studentId = await _mediator.Send(command);
            return Ok(studentId);
        }
    }
}
