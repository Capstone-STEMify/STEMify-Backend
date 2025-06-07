using Identity.Application.Commands.Auth;

namespace Identity.Application.Common.Interfaces;

public interface IOpenIddictApplicationService
{
	Task<AuthorizationResult> ProcessAuthorizationAsync(ProcessAuthorizationCommand command);
	Task<TokenExchangeResult> ProcessTokenExchangeAsync(ProcessTokenExchangeCommand command);
}