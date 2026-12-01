namespace Portfolio.DataAccess.Postgres.Configurations;

internal sealed class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetTokenDbModel>
{
    public void Configure(EntityTypeBuilder<PasswordResetTokenDbModel> builder)
    {
        builder.ToTable("PasswordResetTokens");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasMaxLength(32).IsRequired();
        builder.Property(t => t.UserId).HasMaxLength(32).IsRequired();
        builder.Property(t => t.TokenHash).HasMaxLength(128).IsRequired();

        builder.HasIndex(t => t.TokenHash).IsUnique();
        builder.HasIndex(t => t.UserId);
    }
}