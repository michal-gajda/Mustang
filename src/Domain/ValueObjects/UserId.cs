namespace Mustang.Domain.ValueObjects;

public readonly struct UserId: IEquatable<UserId>
{
    public Guid Value { get; }

    public UserId(Guid value)
    {
        this.Value = value;
    }

    public bool Equals(UserId other)
    {
        return this.Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is UserId other && Equals(other);
    }

    public override int GetHashCode()
    {
        return this.Value.GetHashCode();
    }

    public static bool operator ==(UserId left, UserId right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(UserId left, UserId right)
    {
        return !left.Equals(right);
    }
}
