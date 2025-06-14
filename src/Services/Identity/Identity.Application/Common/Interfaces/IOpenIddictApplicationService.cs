using Identity.Application.Auth.Commands.ProcessAuthorization;
using Identity.Application.Auth.Commands.ProcessTokenExchange;

namespace Identity.Application.Common.Interfaces;

public interface IOpenIddictApplicationService
{
    Task<AuthorizationResult> ProcessAuthorizationAsync(ProcessAuthorizationCommand command);
    Task<TokenExchangeResult> ProcessTokenExchangeAsync(ProcessTokenExchangeCommand command);
}