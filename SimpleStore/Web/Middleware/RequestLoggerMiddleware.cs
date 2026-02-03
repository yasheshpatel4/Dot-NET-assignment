using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;

namespace Web.Middleware
{
    public class RequestLoggerMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"Request received at {DateTime.Now} for path: {context.Request.Path}");
            await _next(context);
        }
    }
}
