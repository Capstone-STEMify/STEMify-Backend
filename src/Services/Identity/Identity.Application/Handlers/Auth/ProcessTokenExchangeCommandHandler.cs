using Identity.Application.Commands.Auth;
using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Handlers.Auth;

public class ProcessTokenExchangeCommandHandler : IRequestHandler<ProcessTokenExchangeCommand, TokenExchangeResult>
{
	private readonly IOpenIddictApplicationService _openIddictService;

	public ProcessTokenExchangeCommandHandler(IOpenIddictApplicationService openIddictService)
	{
		_openIddictService = openIddictService;
	}

	public async Task<TokenExchangeResult> Handle(ProcessTokenExchangeCommand request, CancellationToken cancellationToken)
	{
		return await _openIddictService.ProcessTokenExchangeAsync(request);
	}
}