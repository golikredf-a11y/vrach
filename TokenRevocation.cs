public class TokenRevocationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ITokenRevocationService _tokenRevocationService;

    public TokenRevocationMiddleware(RequestDelegate next, ITokenRevocationService tokenRevocationService)
    {
        _next = next;
        _tokenRevocationService = tokenRevocationService;
    }

    public async Task Invoke(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

        if (!string.IsNullOrEmpty(token) && _tokenRevocationService.IsTokenRevoked(token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Token has been revoked.");
            return;
        }

        await _next(context);
    }
}
