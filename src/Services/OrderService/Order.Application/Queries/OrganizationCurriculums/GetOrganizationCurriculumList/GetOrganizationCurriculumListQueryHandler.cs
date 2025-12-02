using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Interfaces.Grpc;
using Order.Application.Specifications;
using Shared.Protos.Order;
using Shared.Protos.Resource;

namespace Order.Application.Queries.OrganizationCurriculums.GetOrganizationCurriculumList
{
    public class GetOrganizationCurriculumListQueryHandler : IRequestHandler<GetOrganizationCurriculumListQuery, GrpcOrganizationCurriculumList>
    {
        private readonly IOrderUnitOfWork _unitOfWork;
        private readonly IGrpcCurriculumClient _grpcCurriculumClient;
        public GetOrganizationCurriculumListQueryHandler(
            IOrderUnitOfWork unitOfWork,
            IGrpcCurriculumClient grpcCurriculumClient)
        {
            _unitOfWork = unitOfWork;
            _grpcCurriculumClient = grpcCurriculumClient;
        }
        public async Task<GrpcOrganizationCurriculumList> Handle(GetOrganizationCurriculumListQuery request, CancellationToken cancellationToken)
        {
            var spec = new OrganizationCurriculumByOrganizationIdSpecification(request.OrgId);
            var organizationSubscriptions = await _unitOfWork.OrganizationSubscriptionOrders.GetAllAsync(spec, cancellationToken);

            var response = new GrpcOrganizationCurriculumList();

            foreach (var orgSub in organizationSubscriptions)
            {
                // Ensure SubscriptionOrderCurriculums collection is loaded
                var curriculumIds = orgSub.SubscriptionOrderCurriculums.Select(sc => sc.CurriculumId);
                foreach (var curriculumId in curriculumIds)
                {
                    var curriculum = await _grpcCurriculumClient.GetCurriculumByIdAsync(curriculumId);
                    var grpcCurriculum = new OrganizationCurriculumModel
                    {
                        Id = curriculum.Id,
                        Title = curriculum.Title,
                        ImageUrl = curriculum.ImageUrl,
                        Code = curriculum.Code,
                        StartDate = orgSub.StartDate.ToString("o"),
                        EndDate = orgSub.EndDate.ToString("o"),
                        Status = orgSub.Status.ToString(),
                        CourseCount = curriculum.Courses.Count,
                        Description = curriculum.Description
                    };
                    var courses = curriculum.Courses.Select(c => new CourseDetails
                    {
                        Id = c.Id,
                        Title = c.Title,
                        ImageUrl = c.ImageUrl,
                        Description = c.Description,
                        Duration = c.Duration,
                        AgeRangeLabel = c.AgeRangeLabel,
                        Code = c.Code
                    });
                    grpcCurriculum.Courses.AddRange(courses);   
                    response.Curriculums.Add(grpcCurriculum);
                }
            }
            return response;
        }
    }
}
