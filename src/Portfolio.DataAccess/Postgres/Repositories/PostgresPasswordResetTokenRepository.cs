namespace Portfolio.DataAccess.Postgres.Repositories;

internal sealed class PostgresPasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly PortfolioDbContext _context;

    public PostgresPasswordResetTokenRepository(PortfolioDbContext context)
        => _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task AddAsync(PasswordResetToken token, CancellationToken ct = default)
    {
        await _context.PasswordResetTokens.AddAsync(token.Adapt<PasswordResetTokenDbModel>(), ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<PasswordResetToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
    {
        var db = await _context.PasswordResetTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

        return db?.Adapt<PasswordResetToken>();
    }

    public async Task UpdateAsync(PasswordResetToken token, CancellationToken ct = default)
    {
        var db = await _context.PasswordResetTokens.FindAsync([token.Id], ct);
        if (db is null) return;

        db.UsedAt = token.UsedAt;

        await _context.SaveChangesAsync(ct);
    }

    public async Task InvalidateAllForUserAsync(string userId, DateTime now, CancellationToken ct = default)
    {
        await _context.PasswordResetTokens
            .Where(t => t.UserId == userId && t.UsedAt == null && t.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.UsedAt, now), ct);
    }
}