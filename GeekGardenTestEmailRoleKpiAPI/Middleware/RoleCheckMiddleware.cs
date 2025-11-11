namespace GeekGardenTestEmailRoleKpiAPI.Middleware
{
    public class RoleCheckMiddleware
    {
        private readonly RequestDelegate _next;

        public RoleCheckMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue("X-User-Email", out var email))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Missing X-User-Email header");
                return;
            }

            context.Items["UserEmail"] = email.ToString();

            await _next(context);
        }
    }

    public static class RoleCheckMiddlewareExtensions
    {
        public static IApplicationBuilder UseRoleCheck(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RoleCheckMiddleware>();
        }
    }
}
