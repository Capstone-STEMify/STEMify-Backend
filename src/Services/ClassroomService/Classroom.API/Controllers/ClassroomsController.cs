using Classroom.Application.Features.Classrooms.Commands.CreateClassroom;
using Classroom.Application.Features.Classrooms.Queries.GetClassroomById;
using Classroom.Application.Features.Classrooms.Queries.GetClassroomList;
using Classroom.Application.Models.ClassroomModels;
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

        [HttpPost]
        public async Task<ActionResult<ApiSuccessResult<ClassroomModel>>> CreateClassroom([FromForm] CreateClassroomModel createClassroomModel)
        {
            var command = new CreateClassroomCommand(createClassroomModel);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetClassroomById), new { id = result.Id }, new ApiSuccessResult<ClassroomModel>(result));
        }
    }
}
