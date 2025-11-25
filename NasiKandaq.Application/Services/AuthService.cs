using NasiKandaq.Application.DTOs;
using NasiKandaq.Domain.Entities;
using NasiKandaq.Domain.Interfaces;

namespace NasiKandaq.Application.Services;

public class AuthService
{
    private readonly IJwtService _jwtService;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(IJwtService jwtService, IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _jwtService = jwtService;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.ExistsByUsernameAsync(request.Username))
        {
            throw new Exception("Username already exists.");
        }
        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            throw new Exception("Email already exists.");
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);

        var token = _jwtService.GenerateToken(user);
        return new AuthResponse(token, user.Username, user.Email);
    }
    
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Email) 
                   ?? await _userRepository.GetByEmailAsync(request.Email);

        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new Exception("Invalid credentials");

        var token = _jwtService.GenerateToken(user);
        return new AuthResponse(token, user.Username, user.Email);
    }
    
    public async Task LogoutAsync(string token)
    {
        await _jwtService.InvalidateTokenAsync(token);
    }
}