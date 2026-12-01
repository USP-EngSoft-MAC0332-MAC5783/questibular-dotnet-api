namespace Portfolio.Domain.Entities;

/// <summary>
/// Represents a single-use cryptographic token issued for password recovery.
/// </summary>
public sealed class PasswordResetToken
{
    public string Id { get; private set; } = default!;
    public string UserId { get; private set; } = default!;
    public string TokenHash { get; private set; } = default!;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? UsedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private PasswordResetToken() { }

    public static PasswordResetToken Create(
        string userId,
        string tokenHash,
        DateTime expiresAt,
        DateTime now)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId é obrigatório.", nameof(userId));

        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("TokenHash é obrigatório.", nameof(tokenHash));

        return new PasswordResetToken
        {
            Id = Guid.NewGuid().ToString("N"),
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            UsedAt = null,
            CreatedAt = now
        };
    }

    public static PasswordResetToken Reconstitute(
        string id,
        string userId,
        string tokenHash,
        DateTime expiresAt,
        DateTime? usedAt,
        DateTime createdAt)
    {
        return new PasswordResetToken
        {
            Id = id,
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            UsedAt = usedAt,
            CreatedAt = createdAt
        };
    }

    public bool IsValidAt(DateTime now) => UsedAt is null && ExpiresAt > now;

    public void MarkAsUsed(DateTime now)
    {
        if (UsedAt is not null)
            throw new InvalidOperationException("Este token de recuperação já foi utilizado.");

        UsedAt = now;
    }
}