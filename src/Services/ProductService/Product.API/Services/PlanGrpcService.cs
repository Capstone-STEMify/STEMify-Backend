using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Product.Application.Features.Plans.Commands.CreatePlan;
using Product.Application.Features.Plans.Commands.DeletePlan;
using Product.Application.Features.Plans.Commands.UpdatePlan;
using Product.Application.Features.Plans.Queries.GetPlanById;
using Product.Application.Features.Plans.Queries.GetPlanList;
using Shared.Enums;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class PlanGrpcService : GrpcPlanService.GrpcPlanServiceBase
    {
        private readonly IMediator _mediator;

        public PlanGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcPlanResponse> CreatePlan(
            CreatePlanRequest request,
            ServerCallContext context
        )
        {
            var command = new CreatePlanCommand
            {
                Name = request.Name,
                Description = request.Description,
                AccessSupportDetail = request.AccessSupportDetail,
                CurriculumCount = request.CurriculumCount,
                MinStudentSeats = request.MinStudentSeats,
                MaxStudentSeats = request.MaxStudentSeats,
                CurriculumIds = request.CurriculumIds?.ToList() ?? new List<int>()
            };

            var result = await _mediator.Send(command);
            return new GrpcPlanResponse { Plan = result };
        }

        public override async Task<GrpcPlanResponse> GetPlanById(
            GetPlanRequest request,
            ServerCallContext context
        )
        {
            var query = new GetPlanByIdQuery
            {
                Id = request.Id
            };
            var result = await _mediator.Send(query);

            return new GrpcPlanResponse { Plan = result };
        }

        public override async Task<GrpcPlanResponse> UpdatePlan(
            UpdatePlanRequest request,
            ServerCallContext context
        )
        {
            var command = new UpdatePlanCommand
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                AccessSupportDetail = request.AccessSupportDetail,
                CurriculumCount = request.CurriculumCount,
                MinStudentSeats = request.MinStudentSeats,
                MaxStudentSeats = request.MaxStudentSeats,
                CurriculumIds = request.CurriculumIds?.ToList()
            };

            var result = await _mediator.Send(command);
            return new GrpcPlanResponse { Plan = result };
        }

        public override async Task<Empty> DeletePlan(
            DeletePlanRequest request,
            ServerCallContext context
        )
        {
            var command = new DeletePlanCommand { Id = request.Id };
            await _mediator.Send(command);

            return new Empty();
        }

        public override async Task<GrpcPagedPlanResponse> GetPagedPlan(
            GetPlanParams request,
            ServerCallContext context
        )
        {
            var query = new GetPlanListQuery
            {
                Search = request.Search,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                OrderBy = request.OrderBy,
                IsDescending = request.SortDirection != null && request.SortDirection == SortDirection.Desc.ToString(),
            };
            var result = await _mediator.Send(query);

            return result;
        }
    }
}