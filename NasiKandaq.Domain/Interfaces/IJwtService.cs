using NasiKandaq.Domain.Entities;

namespace NasiKandaq.Domain.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
    Task<bool> ValidateTokenAsync(string token);
    Task InvalidateTokenAsync(string token);
    DateTime GetTokenExpiration(string token);
}