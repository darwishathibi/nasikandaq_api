using NasiKandaq.Domain.Interfaces;

namespace NasiKandaq.API.Middlewares;

public class JwtValidationMiddleware
{
    private readonly RequestDelegate _next;
    
    public JwtValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context, IJwtService jwtService)
    {
        // JWT validation logic would go here

        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        
        if (!string.IsNullOrEmpty(token))
        {
            var isValid = await jwtService.ValidateTokenAsync(token);
            if (!isValid)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Token is invalid or blacklisted");
                return;
            }
        }

        await _next(context);
    }
}

public static class JwtValidationMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtValidation(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<JwtValidationMiddleware>();
    }
}