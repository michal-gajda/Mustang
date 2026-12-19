namespace Mustang.Application.Users.Commands;

public sealed record CreateUser : IRequest
{
    public required UserId Id { get; init; }
    public required string Name { get; init; }
}
