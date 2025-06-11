using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Queries.Classrooms;
using Classroom.Application.Specifications.Classrooms;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace Classroom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassroomsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ClassroomsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<ApiSuccessResult<PagedList<ClassroomModel>>>> GetClassroomList([FromQuery] ClassroomParams classroomParams)
        {
            var query = new GetClassroomListQuery(classroomParams);
            var result = await _mediator.Send(query);
            return Ok(new ApiSuccessResult<PagedList<ClassroomModel>>(result));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiSuccessResult<ClassroomModel>>> GetClassroomById(int id)
        {
            var query = new GetClassroomByIdQuery(id);
            var result = await _mediator.Send(query);
            return Ok(new ApiSuccessResult<ClassroomModel>(result));
        }
    }
}
