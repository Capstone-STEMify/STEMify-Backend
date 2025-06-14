using Business.BusinessServices.ClassroomBusiness;
using Business.Models.Classroom;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Protos.Resource;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/classrooms")]
    [ApiController]
    public class ClassroomController : ControllerBase
    {
        private readonly IClassroomBusiness _classroomBusiness;
        public ClassroomController(IClassroomBusiness classroomBusiness)
        {
            _classroomBusiness = classroomBusiness;
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClassroomById (int id)
        {
            var classroom = await _classroomBusiness.GetClassroomByIdAsync(id);
            return Ok(new ApiSuccessResult<ClassroomResponse>(classroom));
        }

        [HttpGet]
        public async Task<IActionResult> GetClassroomList([FromQuery] ClassroomParams classroomParams)
        {
            var courses = await _classroomBusiness.GetPagedClassroomsAsync(classroomParams);
            return Ok(courses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateClassroom([FromBody] ClassroomCreateRequest classroomCreate)
        {
            var classroom = await _classroomBusiness.CreateClassroomAsync(classroomCreate);
            return CreatedAtAction(nameof(GetClassroomById), new { id = classroom.Id }, classroom);
        }
    }
}
