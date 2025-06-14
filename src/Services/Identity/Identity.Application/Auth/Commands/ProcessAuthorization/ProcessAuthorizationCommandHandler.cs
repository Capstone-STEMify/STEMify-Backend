using MediatR;

namespace Identity.Application.Auth.Commands.ProcessAuthorization;

/// <summary>
/// Handler for ProcessAuthorizationCommand
/// </summary>
public class ProcessAuthorizationCommandHandler : IRequestHandler<ProcessAuthorizationCommand, AuthorizationResult>
{
    public ProcessAuthorizationCommandHandler()
    {
    }

    public async Task<AuthorizationResult> Handle(ProcessAuthorizationCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implement authorization logic
        // This is a placeholder implementation

        if (!request.IsAuthenticated)
        {
            return new AuthorizationResult
            {
                Success = false,
                Action = AuthorizationAction.Challenge,
                RedirectUrl = "/Account/Login"
            };
        }

        return new AuthorizationResult
        {
            Success = true,
            Action = AuthorizationAction.Success
        };
    }
}