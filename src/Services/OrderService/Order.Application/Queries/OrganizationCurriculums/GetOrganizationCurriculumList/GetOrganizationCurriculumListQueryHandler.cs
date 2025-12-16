using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Interfaces.Grpc;
using Order.Application.Specifications;
using Shared.Protos.Resource;
using Shared.Protos.Order;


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
            var spec = new OrganizationCurriculumByOrganizationIdSpecification(request.OrgId, request.Status);
            var organizationSubscriptions = await _unitOfWork.OrganizationSubscriptionOrders.GetAllAsync(spec, cancellationToken);

            var flatItems = organizationSubscriptions
                .SelectMany(orgSub =>
                    orgSub.SubscriptionOrderCurriculums.Select(sc => new
                    {
                        CurriculumId = sc.CurriculumId,
                        Subscription = orgSub
                    })
                );
            var groupedByCurriculum = flatItems
                .GroupBy(x => x.CurriculumId);

            var response = new GrpcOrganizationCurriculumList();

            foreach (var curriculumGroup in groupedByCurriculum)
            {
                var curriculum = await _grpcCurriculumClient.GetCurriculumByIdAsync(curriculumGroup.Key);
                var grpcCurriculum = new OrganizationCurriculumModel
                {
                    Id = curriculum.Id,
                    Title = curriculum.Title,
                    ImageUrl = curriculum.ImageUrl,
                    Code = curriculum.Code,
                    Description = curriculum.Description,
                    CourseCount = curriculum.Courses.Count
                };
                // Courses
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

                // GROUP SUBSCRIPTIONS BY STATUS
                var subscriptionGroups = curriculumGroup.GroupBy(x => x.Subscription.Status);
                foreach (var statusGroup in subscriptionGroups)
                {
                    var grpcStatusGroup = new CurriculumSubscriptionGroup
                    {
                        Status = statusGroup.Key.ToString()
                    };

                    grpcStatusGroup.Subscriptions.AddRange(
                        statusGroup.Select(x => new CurriculumSubscriptionInfo
                        {
                            SubscriptionId = x.Subscription.Id,
                            StartDate = x.Subscription.StartDate.ToString("o"),
                            EndDate = x.Subscription.EndDate.ToString("o")
                        })
                    );

                    grpcCurriculum.SubscriptionGroups.Add(grpcStatusGroup);
                }
                response.Curriculums.Add(grpcCurriculum);
            }
            return response;
        }
    }
}
