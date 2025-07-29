using Business.BusinessServices.ClassroomBusiness;
using Business.Models.Classroom;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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

        //[EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClassroomById(int id)
        {
            var classroom = await _classroomBusiness.GetClassroomByIdAsync(id);
            return Ok(new ApiSuccessResult<ClassroomResponse>(classroom));
        }

        [HttpGet]
        public async Task<IActionResult> GetClassroomList(
            [FromQuery] ClassroomParams classroomParams
        )
        {
            var classroomList = await _classroomBusiness.GetPagedClassroomsAsync(classroomParams);
            return Ok(new ApiSuccessResult<PageList<ClassroomResponse>>(classroomList));
        }

        [HttpPost]
        public async Task<IActionResult> CreateClassroom(
            [FromBody] ClassroomCreateRequest classroomCreate
        )
        {
            var classroom = await _classroomBusiness.CreateClassroomAsync(classroomCreate);
            return CreatedAtAction(
                nameof(GetClassroomById),
                new { id = classroom.Id },
                new ApiSuccessResult<ClassroomResponse>(
                    classroom,
                    message: "Successfully create classroom"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateClassroom(
            int id,
            [FromBody] ClassroomUpdateRequest classroomUpdate
        )
        {
            var classroom = await _classroomBusiness.UpdateClassroomAsync(id, classroomUpdate);
            return Ok(
                new ApiSuccessResult<ClassroomResponse>(
                    classroom,
                    message: "Successfully update classroom"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClassroom(int id)
        {
            var result = await _classroomBusiness.DeleteClassroomAsync(id);
            if (!result)
                return BadRequest(new ApiErrorResult("Failed to delete classroom."));
            return Ok(
                new ApiSuccessResult<string?>(null, message: "Successfully delete classroom")
            );
        }
    }
}
