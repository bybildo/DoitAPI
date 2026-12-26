using Application.Utils;

namespace WebApi.Middlewares
{
    public class UserTimezoneMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, IUserTimezoneContext timezoneContext)
        {
            timezoneContext.TimezoneId = context.Request.Headers["X-Timezone"].FirstOrDefault();

            await next(context);
        }
    }
}
