using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ProductivityApi.Data;

namespace ProductivityApi.Security
{
    public class BearerAuthMiddleware : IMiddleware
    {
        private readonly AppDbContext _db;
        public BearerAuthMiddleware(AppDbContext db) => _db = db;

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

            // Deja pasar Swagger, Auth y estáticos (index.html, css, js, imágenes)
            if (path.StartsWith("/swagger")
                || path.StartsWith("/auth")
                || path == "/"
                || path.StartsWith("/index.html")
                || path.StartsWith("/css")
                || path.StartsWith("/js")
                || path.StartsWith("/images")
                || path.StartsWith("/favicon"))
            {
                await next(context);
                return;
            }

            // Valida Bearer en todo lo demás
            string? auth = context.Request.Headers.Authorization;
            if (string.IsNullOrWhiteSpace(auth) || !auth.StartsWith("Bearer "))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Missing or invalid Authorization header.");
                return;
            }

            string tokenValue = auth.Substring("Bearer ".Length).Trim();
            var token = await _db.Tokens.Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Value == tokenValue);

            if (token == null || token.IsRevoked || token.ExpiresAtUtc <= DateTime.UtcNow)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid or expired token.");
                return;
            }

            context.Items["UserId"] = token.UserId;
            context.Items["UserName"] = token.User.UserName;

            await next(context);
        }
    }
}
