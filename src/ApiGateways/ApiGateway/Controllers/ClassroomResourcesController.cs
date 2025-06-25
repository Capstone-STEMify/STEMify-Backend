using Business.BusinessServices.ClassroomResourceBusiness;
using Business.Models.ClassroomResource;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/classrooms/{classroomId}/classroom-resources")]
    [ApiController]
    public class ClassroomResourcesController : ControllerBase
    {
        private readonly IClassroomResourceBusiness _classroomResourceBusiness;

        public ClassroomResourcesController(IClassroomResourceBusiness classroomResourceBusiness)
        {
            _classroomResourceBusiness = classroomResourceBusiness;
        }

        [HttpGet]
        public async Task<IActionResult> GetClassroomResourceList(
            [FromRoute] int classroomId,
            [FromQuery] ClassroomResourceParams classroomResourceParams
        )
        {
            var classroomResourceList =
                await _classroomResourceBusiness.GetPagedClassroomResourcesAsync(
                    classroomId,
                    classroomResourceParams
                );
            return Ok(
                new ApiSuccessResult<PageList<ClassroomResourceResponse>>(classroomResourceList)
            );
        }

        [HttpPost]
        public async Task<IActionResult> CreateClassroomResource(
            [FromBody] ClassroomResourceCreateRequest classroomResourceCreate
        )
        {
            var classroom = await _classroomResourceBusiness.CreateClassroomResourceAsync(
                classroomResourceCreate
            );
            return Ok(
                new ApiSuccessResult<ClassroomResourceResponse>(
                    classroom,
                    message: "Assign resource to classroom successfully"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClassroomResource(int id)
        {
            var result = await _classroomResourceBusiness.DeleteClassroomResourceAsync(id);
            if (!result)
                return BadRequest(
                    new ApiErrorResult("Failed to dremoved resource from classroom.")
                );
            return Ok(
                new ApiSuccessResult<string?>(
                    null,
                    message: "Successfully removed resource from classroom."
                )
            );
        }
    }
}
