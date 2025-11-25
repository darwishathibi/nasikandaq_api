namespace NasiKandaq.Domain.Interfaces;

public interface IBlacklistedTokenRepository
{
    Task<bool> IsTokenBlacklistedAsync(string token);
    Task BlacklistTokenAsync(string token, DateTime expiresAt);
    Task RemoveExpiredTokensAsync();
}