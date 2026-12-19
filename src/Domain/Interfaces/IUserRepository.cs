namespace Mustang.Domain.Interfaces;

using Mustang.Domain.Entities;

public interface IUserRepository
{
    Task<UserEntity?> LoadAsync(UserId id, CancellationToken cancellationToken = default);
    Task SaveAsync(UserEntity entity, CancellationToken cancellationToken = default);
}
