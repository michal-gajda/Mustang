namespace Mustang.Domain.Entities;

public sealed class UserEntity
{
    public UserId Id { get; }

    public string Name { get; private set; } = string.Empty;

    public UserEntity(UserId id, string name)
    {
        this.Id = id;
        this.SetName(name);
    }

    private void SetName(string name)
    {
        this.Name = name;
    }
}
