namespace Mustang.Application.UnitTests.Users.CommandHandlers;

using Mustang.Application.Users.CommandHandlers;
using Mustang.Application.Users.Commands;
using Mustang.Domain.Entities;
using Mustang.Domain.Interfaces;
using NSubstitute;

[TestClass]
public sealed class CreateUserHandlerTests
{
    [TestMethod]
    public async Task Handle_SavesUserWithRequestIdAndName_AndForwardsCancellationToken()
    {
        var repository = Substitute.For<IUserRepository>();

        var handler = new CreateUserHandler(repository);
        var userId = new UserId(Guid.NewGuid());
        var command = new CreateUser
        {
            Id = userId,
            Name = "Alice",
        };
        using var cts = new CancellationTokenSource();

        await handler.Handle(command, cts.Token);

        await repository.Received(1).SaveAsync(
            Arg.Is<UserEntity>(user => user.Id == userId && user.Name == "Alice"),
            cts.Token);
    }
}
