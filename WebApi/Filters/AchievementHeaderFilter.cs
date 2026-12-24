using Application.Achievement;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebApi.Filters
{
    public class AchievementHeaderFilter(AchievementNotificationContext notificationContext) : IAsyncResultFilter
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        };

        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            if (notificationContext.Unlocked.Count > 0)
            {
                var json = JsonSerializer.Serialize(notificationContext.Unlocked, JsonOptions);
                var base64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(json));

                context.HttpContext.Response.Headers["X-Unlocked-Achievements"] = base64;
            }

            await next();
        }
    }
}
