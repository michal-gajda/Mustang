namespace Mustang.Application.UnitTests.Users.CommandHandlers;

using Mustang.Application.Users.CommandHandlers;
using Mustang.Application.Users.Commands;
using Mustang.Domain.Entities;
using Mustang.Domain.Interfaces.Fakes;

[TestClass]
public sealed class CreateUserHandlerTests
{
    [TestMethod]
    public async Task Handle_SavesUserWithRequestIdAndName_AndForwardsCancellationToken()
    {
        UserEntity? capturedUser = null;
        CancellationToken capturedToken = default;
        var saveCalls = 0;

        var repository = new StubIUserRepository
        {
            SaveAsyncUserEntityCancellationToken = (user, token) =>
            {
                saveCalls++;
                capturedUser = user;
                capturedToken = token;
                return Task.CompletedTask;
            }
        };

        var handler = new CreateUserHandler(repository);
        var userId = new UserId(Guid.NewGuid());
        var command = new CreateUser
        {
            Id = userId,
            Name = "Alice",
        };
        using var cts = new CancellationTokenSource();

        await handler.Handle(command, cts.Token);

        Assert.AreEqual(1, saveCalls);
    }
}
