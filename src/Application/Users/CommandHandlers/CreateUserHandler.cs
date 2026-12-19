namespace Mustang.Application.Users.CommandHandlers;

using Mustang.Application.Users.Commands;
using Mustang.Domain.Entities;
using Mustang.Domain.Interfaces;

internal sealed class CreateUserHandler : IRequestHandler<CreateUser>
{
    private readonly IUserRepository userRepository;

    public CreateUserHandler(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public async Task Handle(CreateUser request, CancellationToken cancellationToken)
    {
        var user = new UserEntity(request.Id, request.Name);
        await userRepository.SaveAsync(user, cancellationToken);
    }
}
