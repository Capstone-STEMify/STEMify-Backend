using MediatR;
using Shared.Protos.Order;

namespace Order.Application.Queries.OrganizationCurriculums.GetOrganizationCurriculumList
{
    public class GetOrganizationCurriculumListQuery : IRequest<GrpcOrganizationCurriculumList>
    {
        public int OrgId { get; set; }
    }
}
