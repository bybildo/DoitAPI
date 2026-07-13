using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace WebApi.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);
            //try
            //{
            //    await _next(context);
            //}
            //catch (Exception ex)
            //{
            //    await HandleExceptionAsync(context, ex);
            //    throw ex;
            //}
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = exception switch
            {
                EntityCreationException => (int)HttpStatusCode.BadRequest,
                EntityNotFoundException => (int)HttpStatusCode.Conflict,
                _ => (int)HttpStatusCode.InternalServerError
            };

            var problemDetails = new ProblemDetails
            {
                Status = context.Response.StatusCode,
                Title = exception switch
                {
                    EntityCreationException => "Validation Error",
                    EntityNotFoundException => "Entity Already Exists",
                    _ => "Server Error"
                },
                Detail = exception.Message
            };

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
