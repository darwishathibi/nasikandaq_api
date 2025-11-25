using NasiKandaq.Domain.Entities;
using NasiKandaq.Domain.Interfaces;
using NasiKandaq.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace NasiKandaq.Infrastructure.Repositories;

public class BlacklistedTokenRepository : IBlacklistedTokenRepository
{
    private readonly ApplicationDbContext _context;

    public BlacklistedTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsTokenBlacklistedAsync(string token)
    {
        return await _context.BlacklistedTokens
            .AnyAsync(bt => bt.Token == token && bt.ExpiresAt > DateTime.UtcNow);
    }

    public async Task BlacklistTokenAsync(string token, DateTime expiresAt)
    {
        if (await IsTokenBlacklistedAsync(token))
            return;
        
        var blacklistedToken = new BlacklistedToken
        {
            Token = token,
            ExpiresAt = expiresAt,
            BlacklistedAt = DateTime.UtcNow
        };

        await _context.BlacklistedTokens.AddAsync(blacklistedToken);
        await _context.SaveChangesAsync();
    }
    
    public async Task RemoveExpiredTokensAsync()
    {
        var expiredTokens = _context.BlacklistedTokens
            .Where(bt => bt.ExpiresAt <= DateTime.UtcNow);
        
        _context.BlacklistedTokens.RemoveRange(expiredTokens);
        await _context.SaveChangesAsync();
    }
}