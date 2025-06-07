using Identity.Application.Commands.Auth;
using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Handlers.Auth;

public class ProcessAuthorizationCommandHandler : IRequestHandler<ProcessAuthorizationCommand, AuthorizationResult>
{
	private readonly IOpenIddictApplicationService _openIddictService;

	public ProcessAuthorizationCommandHandler(IOpenIddictApplicationService openIddictService)
	{
		_openIddictService = openIddictService;
	}

	public async Task<AuthorizationResult> Handle(ProcessAuthorizationCommand request, CancellationToken cancellationToken)
	{
		return await _openIddictService.ProcessAuthorizationAsync(request);
	}
}