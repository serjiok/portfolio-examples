using MediatR;
using WebApiApplication.Commands.Users.Notifiactions;
using WebApiApplication.Interfaces;
using WebApiDatabase.Models;

namespace WebApiApplication.Commands.Users;

public sealed class DeleteUserCommand : IRequest
{
    public required Guid Id { get; set; }
}

internal sealed class DeleteUserCommandHandler(IEntityService<Guid, User> userService, IMediator mediator) : IRequestHandler<DeleteUserCommand>
{
    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = (await userService.ReadAsync(x => x.Id == request.Id, null, cancellationToken)).First();
        await userService.DeleteAsync(request.Id, cancellationToken);
        await mediator.Publish(new DeleteUserNotification() { User = user });
    }
}