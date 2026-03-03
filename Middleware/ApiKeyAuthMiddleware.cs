namespace UserManagementAPI.Middleware;

/// <summary>
/// Middleware de autenticación por API Key.
/// Protege todos los endpoints de /api/* requiriendo el header X-Api-Key.
/// La clave se configura en appsettings.json bajo "ApiKey".
/// </summary>
public class ApiKeyAuthMiddleware
{
    private const string ApiKeyHeader = "X-Api-Key";
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyAuthMiddleware> _logger;

    public ApiKeyAuthMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<ApiKeyAuthMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Solo proteger rutas /api/*
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        // Verificar presencia del header
        if (!context.Request.Headers.TryGetValue(ApiKeyHeader, out var receivedKey))
        {
            _logger.LogWarning("[AUTH] Petición sin API Key: {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                message = $"Se requiere el header '{ApiKeyHeader}' para acceder a este recurso"
            });
            return;
        }

        // Validar clave contra la configuración
        var configuredKey = _configuration["ApiKey"];
        if (!string.Equals(receivedKey, configuredKey, StringComparison.Ordinal))
        {
            _logger.LogWarning("[AUTH] API Key inválida desde IP: {IP}",
                context.Connection.RemoteIpAddress);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { message = "API Key inválida" });
            return;
        }

        await _next(context);
    }
}

public static class ApiKeyAuthMiddlewareExtensions
{
    public static IApplicationBuilder UseApiKeyAuth(this IApplicationBuilder app) =>
        app.UseMiddleware<ApiKeyAuthMiddleware>();
}
